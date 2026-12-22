using ExpenseTracker.Core.Entities;

namespace ExpenseTracker.Core.Services;

public class AuthService
{
    private readonly IUserRepository _users;
    private readonly ICategoryRepository _categories;
    private readonly ISecurityService _security;

    // Dependency injection: ASP.NET passes in the real implementations, tests pass in fakes.
    public AuthService(IUserRepository users, ICategoryRepository categories, ISecurityService security)
    {
        _users = users;
        _categories = categories;
        _security = security;
    }

    private static readonly (string Name, string Color)[] StarterCategories =
    [
        ("Food", "#E5484D"), ("Travel", "#E8890C"), ("Rent", "#5B3DF5"),
        ("Shopping", "#C93BAF"), ("Bills", "#0E9F77"),
    ];

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        if (await _users.GetByEmailAsync(email) != null)
            throw new ConflictException("An account with this email already exists.");

        var user = new User
        {
            Name = request.Name.Trim(),
            Email = email,
            PasswordHash = _security.HashPassword(request.Password), // never store the password itself
        };
        await _users.AddAsync(user);

        foreach (var (name, color) in StarterCategories)
            await _categories.AddAsync(new Category { UserId = user.Id, Name = name, Color = color });

        return new AuthResponse(_security.CreateToken(user), user.Name);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var user = await _users.GetByEmailAsync(request.Email.Trim().ToLowerInvariant());
        if (user == null || !_security.VerifyPassword(request.Password, user.PasswordHash))
            throw new InvalidLoginException(); // same message for both cases: don't reveal which was wrong

        return new AuthResponse(_security.CreateToken(user), user.Name);
    }
}
