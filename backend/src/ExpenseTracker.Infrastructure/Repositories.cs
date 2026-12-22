using ExpenseTracker.Core;
using ExpenseTracker.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Infrastructure;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _db;

    public UserRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<User?> GetByEmailAsync(string email)
    {
        return _db.Users.FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task AddAsync(User user)
    {
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
    }
}

public class CategoryRepository : ICategoryRepository
{
    private readonly AppDbContext _db;

    public CategoryRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<List<Category>> GetAllAsync(int userId)
    {
        return _db.Categories
            .Where(c => c.UserId == userId)
            .OrderBy(c => c.Name)
            .ToListAsync();
    }

    public Task<Category?> GetAsync(int userId, int id)
    {
        return _db.Categories
            .FirstOrDefaultAsync(c => c.UserId == userId && c.Id == id);
    }

    public Task<bool> HasExpensesAsync(int categoryId)
    {
        return _db.Expenses.AnyAsync(e => e.CategoryId == categoryId);
    }

    public async Task AddAsync(Category category)
    {
        _db.Categories.Add(category);
        await _db.SaveChangesAsync();
    }

    public Task UpdateAsync(Category category)
    {
        return _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Category category)
    {
        _db.Categories.Remove(category);
        await _db.SaveChangesAsync();
    }
}

public class ExpenseRepository : IExpenseRepository
{
    private readonly AppDbContext _db;

    public ExpenseRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<List<Expense>> GetRangeAsync(
        int userId,
        DateOnly from,
        DateOnly to)
    {
        return _db.Expenses
            .Include(e => e.Category)
            .Where(e =>
                e.UserId == userId &&
                e.Date >= from &&
                e.Date <= to)
            .ToListAsync();
    }

    public Task<Expense?> GetAsync(int userId, int id)
    {
        return _db.Expenses
            .Include(e => e.Category)
            .FirstOrDefaultAsync(e =>
                e.UserId == userId &&
                e.Id == id);
    }

    public async Task AddAsync(Expense expense)
    {
        _db.Expenses.Add(expense);
        await _db.SaveChangesAsync();
    }

    public Task UpdateAsync(Expense expense)
    {
        return _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Expense expense)
    {
        _db.Expenses.Remove(expense);
        await _db.SaveChangesAsync();
    }
}