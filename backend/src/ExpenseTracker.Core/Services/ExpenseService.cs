using ExpenseTracker.Core.Entities;

namespace ExpenseTracker.Core.Services;

public class ExpenseService
{
    private readonly IExpenseRepository _expenses;
    private readonly ICategoryRepository _categories;

    public ExpenseService(IExpenseRepository expenses, ICategoryRepository categories)
    {
        _expenses = expenses;
        _categories = categories;
    }

    public async Task<List<ExpenseResponse>> GetForMonthAsync(int userId, int year, int month)
    {
        var items = await _expenses.GetRangeAsync(userId, FirstDay(year, month), LastDay(year, month));
        return items
            .OrderByDescending(e => e.Date)
            .ThenByDescending(e => e.Id)
            .Select(ToResponse)
            .ToList();
    }

    /// <summary>The monthly summary: total spent, and the total for each category.</summary>
    public async Task<SummaryResponse> GetSummaryAsync(int userId, int year, int month)
    {
        var items = await _expenses.GetRangeAsync(userId, FirstDay(year, month), LastDay(year, month));
        var categories = await _categories.GetAllAsync(userId);

        var byCategory = categories
            .Select(c =>
            {
                var mine = items.Where(e => e.CategoryId == c.Id).ToList();
                return new CategoryTotal(c.Id, c.Name, c.Color, mine.Sum(e => e.Amount), mine.Count);
            })
            .Where(t => t.Count > 0)
            .OrderByDescending(t => t.Total)
            .ToList();

        return new SummaryResponse(items.Sum(e => e.Amount), byCategory);
    }

    public async Task<ExpenseResponse> CreateAsync(int userId, ExpenseRequest request)
    {
        var category = await FindCategoryAsync(userId, request.CategoryId);

        var expense = new Expense { UserId = userId };
        Fill(expense, request, category);
        await _expenses.AddAsync(expense);
        return ToResponse(expense);
    }

    public async Task<ExpenseResponse> UpdateAsync(int userId, int id, ExpenseRequest request)
    {
        var expense = await _expenses.GetAsync(userId, id) ?? throw new NotFoundException("Expense not found.");
        var category = await FindCategoryAsync(userId, request.CategoryId);

        Fill(expense, request, category);
        await _expenses.UpdateAsync(expense);
        return ToResponse(expense);
    }

    public async Task DeleteAsync(int userId, int id)
    {
        var expense = await _expenses.GetAsync(userId, id) ?? throw new NotFoundException("Expense not found.");
        await _expenses.DeleteAsync(expense);
    }

    // The category must belong to the same user, or an expense could be filed under someone else's.
    private async Task<Category> FindCategoryAsync(int userId, int categoryId) =>
        await _categories.GetAsync(userId, categoryId) ?? throw new NotFoundException("Category not found.");

    private static void Fill(Expense expense, ExpenseRequest request, Category category)
    {
        expense.Description = request.Description.Trim();
        expense.Amount = Math.Round(request.Amount, 2);
        expense.Date = request.Date!.Value;
        expense.CategoryId = category.Id;
        expense.Category = category;
    }

    private static DateOnly FirstDay(int year, int month) => new(year, month, 1);

    private static DateOnly LastDay(int year, int month) => FirstDay(year, month).AddMonths(1).AddDays(-1);

    private static ExpenseResponse ToResponse(Expense e) =>
        new(e.Id, e.Description, e.Amount, e.Date, e.CategoryId, e.Category?.Name ?? "", e.Category?.Color ?? "");
}
