using ExpenseTracker.Core;
using ExpenseTracker.Core.Entities;

namespace ExpenseTracker.Tests;

// Fake repositories keep data in a List instead of a database, so tests are fast and need no setup.
// This only works because the services depend on interfaces, not on EF Core.

public class FakeUserRepository : IUserRepository
{
    public List<User> Users { get; } = [];

    public Task<User?> GetByEmailAsync(string email) => Task.FromResult(Users.FirstOrDefault(u => u.Email == email));

    public Task AddAsync(User user)
    {
        user.Id = Users.Count + 1;
        Users.Add(user);
        return Task.CompletedTask;
    }
}

public class FakeCategoryRepository : ICategoryRepository
{
    public List<Category> Items { get; } = [];
    public HashSet<int> UsedCategoryIds { get; } = [];

    public Task<List<Category>> GetAllAsync(int userId) => Task.FromResult(Items.Where(c => c.UserId == userId).ToList());

    public Task<Category?> GetAsync(int userId, int id) =>
        Task.FromResult(Items.FirstOrDefault(c => c.UserId == userId && c.Id == id));

    public Task<bool> HasExpensesAsync(int categoryId) => Task.FromResult(UsedCategoryIds.Contains(categoryId));

    public Task AddAsync(Category category)
    {
        category.Id = Items.Count + 1;
        Items.Add(category);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Category category) => Task.CompletedTask;

    public Task DeleteAsync(Category category)
    {
        Items.Remove(category);
        return Task.CompletedTask;
    }
}

public class FakeExpenseRepository : IExpenseRepository
{
    public List<Expense> Items { get; } = [];

    public Task<List<Expense>> GetRangeAsync(int userId, DateOnly from, DateOnly to) =>
        Task.FromResult(Items.Where(e => e.UserId == userId && e.Date >= from && e.Date <= to).ToList());

    public Task<Expense?> GetAsync(int userId, int id) =>
        Task.FromResult(Items.FirstOrDefault(e => e.UserId == userId && e.Id == id));

    public Task AddAsync(Expense expense)
    {
        expense.Id = Items.Count + 1;
        Items.Add(expense);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Expense expense) => Task.CompletedTask;

    public Task DeleteAsync(Expense expense)
    {
        Items.Remove(expense);
        return Task.CompletedTask;
    }
}

public class FakeSecurityService : ISecurityService
{
    public string HashPassword(string password) => "hashed:" + password;
    public bool VerifyPassword(string password, string hash) => hash == "hashed:" + password;
    public string CreateToken(User user) => "token-" + user.Id;
}
