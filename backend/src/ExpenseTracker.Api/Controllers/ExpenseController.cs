using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using ExpenseTracker.Core;
using ExpenseTracker.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/expenses")]
public class ExpensesController : ControllerBase
{
    private readonly ExpenseService _expenses;
    public ExpensesController(ExpenseService expenses) { _expenses = expenses; }

    private int UserId => int.Parse(User.FindFirstValue("sub")!);

    // GET api/expenses?year=2026&month=12
    [HttpGet]
    public Task<List<ExpenseResponse>> GetMonth([Range(2000, 2100)] int year, [Range(1, 12)] int month) =>
        _expenses.GetForMonthAsync(UserId, year, month);

    // GET api/expenses/summary?year=2026&month=12
    [HttpGet("summary")]
    public Task<SummaryResponse> GetSummary([Range(2000, 2100)] int year, [Range(1, 12)] int month) =>
        _expenses.GetSummaryAsync(UserId, year, month);

    [HttpPost]
    public async Task<IActionResult> Create(ExpenseRequest request) =>
        StatusCode(201, await _expenses.CreateAsync(UserId, request));

    [HttpPut("{id:int}")]
    public Task<ExpenseResponse> Update(int id, ExpenseRequest request) =>
        _expenses.UpdateAsync(UserId, id, request);

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _expenses.DeleteAsync(UserId, id);
        return NoContent();
    }
}
