using ExpenseTracker.Core.Entities;

namespace ExpenseTracker.Core;

// Core only says WHAT it needs. Infrastructure decides HOW (EF Core, hashing, JWT).
// That is why Core never needs to know about the database.

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);
    Task AddAsync(User user);
}

public interface ICategoryRepository
{
    Task<List<Category>> GetAllAsync(int userId);
    Task<Category?> GetAsync(int userId, int id);
    Task<bool> HasExpensesAsync(int categoryId);
    Task AddAsync(Category category);
    Task UpdateAsync(Category category);
    Task DeleteAsync(Category category);
}

public interface IExpenseRepository
{
    Task<List<Expense>> GetRangeAsync(int userId, DateOnly from, DateOnly to);
    Task<Expense?> GetAsync(int userId, int id);
    Task AddAsync(Expense expense);
    Task UpdateAsync(Expense expense);
    Task DeleteAsync(Expense expense);
}

public interface ISecurityService
{
    string HashPassword(string password);
    bool VerifyPassword(string password, string hash);
    string CreateToken(User user);
}
