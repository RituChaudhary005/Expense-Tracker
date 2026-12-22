namespace ExpenseTracker.Core.Entities;

public class User
{
    public int Id { get; set; }

    public string Name { get; set; } = "";

    public string Email { get; set; } = "";

    public string PasswordHash { get; set; } = "";
}

public class Category
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string Name { get; set; } = "";

    public string Color { get; set; } = "";
}

public class Expense
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int CategoryId { get; set; }

    public Category? Category { get; set; }

    public string Description { get; set; } = "";

    public decimal Amount { get; set; }

    public DateOnly Date { get; set; }
}