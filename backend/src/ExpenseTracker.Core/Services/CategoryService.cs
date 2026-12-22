using ExpenseTracker.Core.Entities;

namespace ExpenseTracker.Core.Services;

public class CategoryService
{
    private readonly ICategoryRepository _categories;

    public CategoryService(ICategoryRepository categories)
    {
        _categories = categories;
    }

    public async Task<List<CategoryResponse>> GetAllAsync(int userId) =>
        (await _categories.GetAllAsync(userId)).Select(ToResponse).ToList();

    public async Task<CategoryResponse> CreateAsync(int userId, CategoryRequest request)
    {
        await EnsureNameIsFreeAsync(userId, request.Name, null);

        var category = new Category { UserId = userId, Name = request.Name.Trim(), Color = request.Color };
        await _categories.AddAsync(category);
        return ToResponse(category);
    }

    public async Task<CategoryResponse> UpdateAsync(int userId, int id, CategoryRequest request)
    {
        var category = await FindAsync(userId, id);
        await EnsureNameIsFreeAsync(userId, request.Name, id);

        category.Name = request.Name.Trim();
        category.Color = request.Color;
        await _categories.UpdateAsync(category);
        return ToResponse(category);
    }

    public async Task DeleteAsync(int userId, int id)
    {
        var category = await FindAsync(userId, id);
        if (await _categories.HasExpensesAsync(id))
            throw new ConflictException($"{category.Name} still has expenses. Delete or move them first.");

        await _categories.DeleteAsync(category);
    }

    // Looking up by userId as well as id means one user can never reach another user's category.
    private async Task<Category> FindAsync(int userId, int id) =>
        await _categories.GetAsync(userId, id) ?? throw new NotFoundException("Category not found.");

    private async Task EnsureNameIsFreeAsync(int userId, string name, int? ignoreId)
    {
        var taken = (await _categories.GetAllAsync(userId)).Any(c =>
            c.Id != ignoreId && c.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase));
        if (taken) throw new ConflictException($"You already have a category called {name.Trim()}.");
    }

    private static CategoryResponse ToResponse(Category c) => new(c.Id, c.Name, c.Color);
}
