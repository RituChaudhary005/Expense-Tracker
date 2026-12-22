# Kharcha: Expense Tracker

Log expenses by category and see a monthly summary with a colour bar showing where the money went.

**Stack:** ASP.NET Core Web API (.NET 10), Entity Framework Core, SQL Server, JWT login, React (Vite).

## Features

- Register and log in (passwords are hashed, login uses a JWT token)
- Add, edit, delete and search expenses, and filter them by category
- Add, edit and delete categories (a category that still has expenses cannot be deleted)
- Monthly overview: total spent, spending per category, recent expenses
- Validation in the browser and in the API
- Unit tests for the business rules

## Requirements

- .NET 10 SDK
- Node.js (LTS)
- SQL Server Express or LocalDB, running
- SQL Server Management Studio (SSMS), optional, for viewing the data

## Setup

### 1. Set your SQL Server name

Open `backend/src/ExpenseTracker.Api/appsettings.json` and set `Server=` to the name you use to connect in SSMS:

```json
"ConnectionStrings": {
  "Default": "Server=localhost\\SQLEXPRESS;Database=ExpenseTracker;Trusted_Connection=True;TrustServerCertificate=True"
}
```

| Your server | Value for `Server=` (JSON needs `\\`) |
| --- | --- |
| SQL Server Express | `localhost\\SQLEXPRESS` |
| LocalDB | `(localdb)\\MSSQLLocalDB` |
| Default instance | `localhost` |

The `ExpenseTracker` database and its three tables are created automatically on the first run.

If you log in with a SQL username and password instead, keep the string out of Git:

```bash
cd backend/src/ExpenseTracker.Api
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:Default" "Server=localhost\SQLEXPRESS;Database=ExpenseTracker;User Id=YOUR_USER;Password=YOUR_PASSWORD;TrustServerCertificate=True"
```

### 2. Run the API

```bash
cd backend
dotnet run --project src/ExpenseTracker.Api
```

The API runs at http://localhost:5080 and Swagger is at http://localhost:5080/swagger.
It must run in the Development environment, which `Properties/launchSettings.json` sets.
In development it also creates a demo account with sample data.

### 3. Run the frontend (second terminal)

```bash
cd frontend
cp .env.example .env        # Windows: copy .env.example .env
npm install
npm run dev
```

Open http://localhost:5173 and log in with:

```
demo@example.com
Demo@123
```

Or create your own account on the Register page.

### 4. Run the tests

```bash
cd backend
dotnet test
```

## Project structure

```
backend/
  ExpenseTracker.sln
  src/
    ExpenseTracker.Core/              Business rules. Depends on nothing.
      Entities/Entities.cs              User, Category, Expense
      Dtos.cs                           Request/response shapes and validation rules
      Interfaces.cs                     What Core needs (repositories, security)
      Exceptions.cs                     NotFound, Conflict, InvalidLogin
      Services/                         AuthService, CategoryService, ExpenseService
    ExpenseTracker.Infrastructure/    Talks to the outside world
      AppDbContext.cs                   EF Core: tables, lengths, relationships
      Repositories.cs                   Database queries
      SecurityService.cs                Password hashing and JWT tokens
    ExpenseTracker.Api/               HTTP only
      Controllers/                      Auth, Categories, Expenses
      Program.cs                        Dependency injection, login, CORS, error handling
      DemoData.cs                       Sample data (development only)
      appsettings*.json                 Configuration
  tests/ExpenseTracker.Tests/         xUnit tests (Fakes.cs = in-memory repositories)
frontend/
  src/
    pages/                            AuthPage, DashboardPage, ExpensesPage, CategoriesPage
    components/                       Layout, MonthPicker, Field, ExpenseForm, ExpenseList
    hooks/                            useFetch (loading/error/data), useMonth
    services/api.js                   Every HTTP call
    context/AuthContext.jsx           Who is logged in
    utils/format.js                   Money and date formatting
```

**Dependency rule:** Api and Infrastructure depend on Core; Core depends on nothing.
Because Core only knows interfaces, its rules are tested with fake repositories and no database,
and SQL Server could be replaced by changing Infrastructure only.

## How one request flows: adding an expense

1. `ExpenseForm` validates the fields and calls `saveExpense()` in `services/api.js`.
2. Axios sends `POST /api/expenses` with the token in the `Authorization` header.
3. The API checks the token and the rules in `Dtos.cs`. Invalid input gets a 400.
4. `ExpensesController` reads the user id from the token and calls `ExpenseService`.
5. The service checks the category belongs to that user, cleans the values, and calls the repository.
6. `ExpenseRepository` saves the row to SQL Server through EF Core.
7. The response returns, the form closes and the list reloads.

## API

All endpoints except auth need `Authorization: Bearer <token>`.

| Method | Path | Purpose |
| --- | --- | --- |
| POST | `/api/auth/register` | Create account, returns a token |
| POST | `/api/auth/login` | Log in, returns a token |
| GET, POST | `/api/categories` | List, create |
| PUT, DELETE | `/api/categories/{id}` | Update; delete (409 if it still has expenses) |
| GET | `/api/expenses?year=2026&month=12` | Expenses of one month |
| GET | `/api/expenses/summary?year=2026&month=12` | Month total and total per category |
| POST | `/api/expenses` | Create |
| PUT, DELETE | `/api/expenses/{id}` | Update, delete |

Status codes used: 200, 201, 204, 400 (validation), 401 (not logged in or wrong login), 404 (not found), 409 (conflict).

## Configuration

| Setting | File | Purpose |
| --- | --- | --- |
| `ConnectionStrings:Default` | `appsettings.json` | SQL Server connection |
| `Cors:Origins` | `appsettings.json` | Frontend address allowed to call the API (`http://localhost:5173`) |
| `Jwt:Key` | `appsettings.Development.json` | Token signing key (development only) |
| `SeedDemoData` | `appsettings.Development.json` | Adds the demo account |
| `ResetDatabase` | `appsettings.Development.json` | `true` deletes and rebuilds the database on the next run |
| `VITE_API_URL` | `frontend/.env` | API address used by React. Restart `npm run dev` after changing it |

## Troubleshooting

| Problem | Fix |
| --- | --- |
| `Set Jwt:Key (32+ characters)` on start | The API is not in Development mode. Check `ASPNETCORE_ENVIRONMENT` in `launchSettings.json` |
| Cannot connect to SQL Server | The `Server=` name must match SSMS exactly. Start the SQL Server service in `services.msc` |
| Certificate chain not trusted | Keep `TrustServerCertificate=True` in the connection string |
| Tables missing or `Invalid column name` | The database is out of step with the code. Set `ResetDatabase` to `true`, run the API once, then set it back to `false` |
| Browser shows `undefined/api/...` | Create `frontend/.env` with `VITE_API_URL=http://localhost:5080` and restart `npm run dev` |
| `Cannot reach the server` in React | The API is not running, or the port in `.env` differs from the API's "Now listening" port |
| CORS error in the browser console | `Cors:Origins` must contain `http://localhost:5173` |
| A 500 error | In development the real message appears in the response and in the API terminal |

## Design decisions

- Every query filters by the logged-in user's id, taken from the token, so users cannot reach each other's data.
- Money is `decimal`, stored as `decimal(18,2)`. Dates are `DateOnly`.
- Passwords are stored as salted PBKDF2 hashes, never as typed.
- Validation runs in the browser (quick feedback) and in the API (real protection).
- Totals and filters on the frontend are calculated from loaded data, not stored in state.

## Known limitations

- The database is created with `EnsureCreated()`. A production project would use EF Core migrations so schema changes can be applied to an existing database.
- The development JWT key is in `appsettings.Development.json`. A real deployment must set `Jwt__Key` as an environment variable and keep it out of Git.
- The token is kept in `localStorage`. A production app would prefer an HttpOnly cookie.
- Only the services are unit tested; controllers and repositories are not.
- Each page starts on the current month; the chosen month is not remembered between pages.