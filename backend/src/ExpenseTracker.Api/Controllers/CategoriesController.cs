using System.Security.Claims;
using ExpenseTracker.Core;
using ExpenseTracker.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Api.Controllers;

[ApiController]
[Authorize] // a valid login token is required for every endpoint here
[Route("api/categories")]
public class CategoriesController : ControllerBase
{
    private readonly CategoryService _categories;
    public CategoriesController(CategoryService categories) { _categories = categories; }

    // The logged-in user's id comes from the token, never from the request body.
    private int UserId => int.Parse(User.FindFirstValue("sub")!);

    [HttpGet]
    public Task<List<CategoryResponse>> GetAll() => _categories.GetAllAsync(UserId);

    [HttpPost]
    public async Task<IActionResult> Create(CategoryRequest request) =>
        StatusCode(201, await _categories.CreateAsync(UserId, request));

    [HttpPut("{id:int}")]
    public Task<CategoryResponse> Update(int id, CategoryRequest request) =>
        _categories.UpdateAsync(UserId, id, request);

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _categories.DeleteAsync(UserId, id);
        return NoContent();
    }
}
