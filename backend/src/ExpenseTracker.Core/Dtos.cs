using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Core;

// DTOs are the shapes that travel over HTTP. The attributes are the validation rules:
// ASP.NET checks them before the controller runs and replies 400 if they fail.

public class RegisterRequest
{
    [Required, StringLength(60)] public string Name { get; set; } = "";
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required, MinLength(8)] public string Password { get; set; } = "";
}

public class LoginRequest
{
    [Required] public string Email { get; set; } = "";
    [Required] public string Password { get; set; } = "";
}

public record AuthResponse(string Token, string Name);

public class CategoryRequest
{
    [Required, StringLength(30)] public string Name { get; set; } = "";
    [Required, RegularExpression("^#[0-9A-Fa-f]{6}$")] public string Color { get; set; } = "";
}

public record CategoryResponse(int Id, string Name, string Color);

public class ExpenseRequest
{
    [Required, StringLength(100)] public string Description { get; set; } = "";
    [Range(0.01, 10000000)] public decimal Amount { get; set; }
    [Required] public DateOnly? Date { get; set; } // nullable so "missing" can be detected
    [Range(1, int.MaxValue)] public int CategoryId { get; set; }
}

public record ExpenseResponse(
    int Id, string Description, decimal Amount, DateOnly Date,
    int CategoryId, string CategoryName, string CategoryColor);

public record CategoryTotal(int CategoryId, string Name, string Color, decimal Total, int Count);

public record SummaryResponse(decimal Total, List<CategoryTotal> Categories);
