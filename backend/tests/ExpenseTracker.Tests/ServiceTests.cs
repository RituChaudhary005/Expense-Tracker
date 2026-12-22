using ExpenseTracker.Core;
using ExpenseTracker.Core.Entities;
using ExpenseTracker.Core.Services;
using Xunit;

namespace ExpenseTracker.Tests;

// Each test follows Arrange (set up), Act (call the service), Assert (check the result).

public class AuthServiceTests
{
    private readonly FakeUserRepository _users = new();
    private readonly FakeCategoryRepository _categories = new();
    private readonly AuthService _service;

    public AuthServiceTests()
    {
        _service = new AuthService(_users, _categories, new FakeSecurityService());
    }

    private static RegisterRequest NewUser(string email = "asha@example.com") =>
        new() { Name = "Asha", Email = email, Password = "Secret123" };

    [Fact]
    public async Task Register_StoresHashedPassword_AndCreatesStarterCategories()
    {
        await _service.RegisterAsync(NewUser());

        Assert.NotEqual("Secret123", _users.Users[0].PasswordHash);
        Assert.Equal(5, _categories.Items.Count);
    }

    [Fact]
    public async Task Register_RejectsDuplicateEmail_EvenWithDifferentCase()
    {
        await _service.RegisterAsync(NewUser());

        await Assert.ThrowsAsync<ConflictException>(() => _service.RegisterAsync(NewUser("ASHA@example.com")));
    }

    [Fact]
    public async Task Login_RejectsWrongPassword()
    {
        await _service.RegisterAsync(NewUser());

        await Assert.ThrowsAsync<InvalidLoginException>(
            () => _service.LoginAsync(new LoginRequest { Email = "asha@example.com", Password = "wrong" }));
    }
}

public class CategoryServiceTests
{
    private readonly FakeCategoryRepository _repository = new();
    private readonly CategoryService _service;

    public CategoryServiceTests()
    {
        _service = new CategoryService(_repository);
    }

    private static CategoryRequest Request(string name) => new() { Name = name, Color = "#E5484D" };

    [Fact]
    public async Task Create_RejectsDuplicateName()
    {
        await _service.CreateAsync(1, Request("Food"));

        await Assert.ThrowsAsync<ConflictException>(() => _service.CreateAsync(1, Request(" food ")));
    }

    [Fact]
    public async Task Delete_RejectsCategoryThatStillHasExpenses()
    {
        var food = await _service.CreateAsync(1, Request("Food"));
        _repository.UsedCategoryIds.Add(food.Id);

        await Assert.ThrowsAsync<ConflictException>(() => _service.DeleteAsync(1, food.Id));
    }

    [Fact]
    public async Task Update_CannotTouchAnotherUsersCategory()
    {
        var food = await _service.CreateAsync(1, Request("Food"));

        await Assert.ThrowsAsync<NotFoundException>(() => _service.UpdateAsync(2, food.Id, Request("Mine now")));
    }
}

public class ExpenseServiceTests
{
    private readonly FakeExpenseRepository _expenses = new();
    private readonly FakeCategoryRepository _categories = new();
    private readonly ExpenseService _service;

    public ExpenseServiceTests()
    {
        _categories.Items.Add(new Category { Id = 1, UserId = 1, Name = "Food", Color = "#E5484D" });
        _categories.Items.Add(new Category { Id = 2, UserId = 1, Name = "Travel", Color = "#E8890C" });
        _service = new ExpenseService(_expenses, _categories);
    }

    private static ExpenseRequest Request(string description, decimal amount, int categoryId, int month, int day) =>
        new() { Description = description, Amount = amount, CategoryId = categoryId, Date = new DateOnly(2026, month, day) };

    [Fact]
    public async Task Create_TrimsDescription_AndRoundsAmountToTwoDecimals()
    {
        var created = await _service.CreateAsync(1, Request("  Lunch  ", 99.999m, 1, 12, 3));

        Assert.Equal("Lunch", created.Description);
        Assert.Equal(100m, created.Amount);
    }

    [Fact]
    public async Task Create_RejectsACategoryBelongingToAnotherUser()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => _service.CreateAsync(2, Request("Lunch", 100, 1, 12, 3)));
        Assert.Empty(_expenses.Items);
    }

    [Fact]
    public async Task GetForMonth_ReturnsOnlyThatMonth_NewestFirst()
    {
        await _service.CreateAsync(1, Request("Old", 10, 1, 11, 30));
        await _service.CreateAsync(1, Request("First", 10, 1, 12, 1));
        await _service.CreateAsync(1, Request("Last", 10, 1, 12, 31));

        var result = await _service.GetForMonthAsync(1, 2026, 12);

        Assert.Equal(2, result.Count);
        Assert.Equal("Last", result[0].Description);
    }

    [Fact]
    public async Task Summary_TotalsEachCategory_AndIgnoresOtherMonths()
    {
        await _service.CreateAsync(1, Request("Lunch", 120, 1, 12, 1));
        await _service.CreateAsync(1, Request("Dinner", 80, 1, 12, 31));
        await _service.CreateAsync(1, Request("Taxi", 50, 2, 12, 5));
        await _service.CreateAsync(1, Request("Last month", 999, 1, 11, 30));

        var summary = await _service.GetSummaryAsync(1, 2026, 12);

        Assert.Equal(250m, summary.Total);
        Assert.Equal(2, summary.Categories.Count);
        Assert.Equal("Food", summary.Categories[0].Name); // biggest first
        Assert.Equal(200m, summary.Categories[0].Total);
    }
}
