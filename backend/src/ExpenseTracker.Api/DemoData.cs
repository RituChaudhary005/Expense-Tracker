using ExpenseTracker.Core;
using ExpenseTracker.Core.Services;

namespace ExpenseTracker.Api;

/// <summary>Development only: creates demo@example.com with some sample expenses.</summary>
public static class DemoData
{
    private static readonly (string Category, string Description, decimal Amount, int DaysAgo)[] Samples =
    [
        ("Rent", "House rent", 14000, 12), ("Bills", "Electricity bill", 1450, 10),
        ("Bills", "Wi-Fi recharge", 799, 9), ("Food", "Groceries", 2340, 11),
        ("Food", "Lunch with team", 620, 7), ("Food", "Dinner order", 485, 4),
        ("Food", "Coffee", 240, 1), ("Travel", "Metro card top-up", 500, 11),
        ("Travel", "Cab to airport", 920, 5), ("Shopping", "Running shoes", 2899, 6),
        ("Shopping", "Birthday gift", 1200, 2), ("Travel", "Auto to office", 180, 0),
        ("Rent", "House rent", 14000, 42), ("Food", "Groceries", 2610, 38),
        ("Bills", "Electricity bill", 1380, 40), ("Shopping", "Jacket", 3199, 33),
    ];

    public static async Task AddAsync(IServiceProvider services)
    {
        var users = services.GetRequiredService<IUserRepository>();
        if (await users.GetByEmailAsync("demo@example.com") != null) return;

        await services.GetRequiredService<AuthService>().RegisterAsync(
            new RegisterRequest { Name = "Asha", Email = "demo@example.com", Password = "Demo@123" });
        var user = (await users.GetByEmailAsync("demo@example.com"))!;

        var categories = await services.GetRequiredService<CategoryService>().GetAllAsync(user.Id);
        var expenses = services.GetRequiredService<ExpenseService>();
        var today = DateOnly.FromDateTime(DateTime.Today);

        foreach (var (category, description, amount, daysAgo) in Samples)
        {
            await expenses.CreateAsync(user.Id, new ExpenseRequest
            {
                Description = description,
                Amount = amount,
                Date = today.AddDays(-daysAgo),
                CategoryId = categories.First(c => c.Name == category).Id,
            });
        }
    }
}
