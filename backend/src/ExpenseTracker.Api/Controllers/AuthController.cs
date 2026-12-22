using ExpenseTracker.Core;
using ExpenseTracker.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Api.Controllers;

// Controllers only handle HTTP: read the request, call a Core service, return the result.
[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AuthService _auth;
    public AuthController(AuthService auth) { _auth = auth; }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request) =>
        StatusCode(201, await _auth.RegisterAsync(request));

    [HttpPost("login")]
    public async Task<AuthResponse> Login(LoginRequest request) => await _auth.LoginAsync(request);
}
