using System.Security.Claims;

using ExpenseTracker.Application.DTOs.Expenses;
using ExpenseTracker.Application.Interfaces;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class ExpensesController : ControllerBase
{
    private readonly IExpenseService _expenseService;

    public ExpensesController(
        IExpenseService expenseService)
    {
        _expenseService = expenseService;
    }

    private Guid GetUserId()
    {
        var userId =
            User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new UnauthorizedAccessException(
                "User identifier not found in token.");
        }

        return Guid.Parse(userId);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ExpenseResponse>>>
        GetAll()
    {
        return Ok(
            await _expenseService.GetAllAsync(
                GetUserId()));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ExpenseResponse>>
        GetById(Guid id)
    {
        var expense =
            await _expenseService.GetByIdAsync(id);

        if (expense is null)
            return NotFound();

        return Ok(expense);
    }

    [HttpPost]
    public async Task<IActionResult>
        Create(CreateExpenseRequest request)
    {
        await _expenseService.CreateAsync(
            GetUserId(),
            request);

        return Ok();
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult>
        Update(
            Guid id,
            UpdateExpenseRequest request)
    {
        await _expenseService.UpdateAsync(
            id,
            GetUserId(),
            request);

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult>
        Delete(Guid id)
    {
        await _expenseService.DeleteAsync(
            id,
            GetUserId());

        return NoContent();
    }
}