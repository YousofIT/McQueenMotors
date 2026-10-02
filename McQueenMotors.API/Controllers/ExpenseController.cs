using Microsoft.AspNetCore.Authorization;
using McQueenMotors.Application.DTOs;
using McQueenMotors.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace McQueenMotors.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ExpenseController : ControllerBase
{
    private readonly IExpenseService _expenseService;

    public ExpenseController(IExpenseService expenseService)
    {
        _expenseService = expenseService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ExpenseDto>>> GetAll()
    {
        var expenses = await _expenseService.GetAllAsync();

        return Ok(expenses);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ExpenseDto>> GetById(int id)
    {
        var expense = await _expenseService.GetByIdAsync(id);

        if (expense == null)
        {
            return NotFound();
        }

        return Ok(expense);
    }

    [HttpGet("car/{carId}")]
    public async Task<ActionResult<IEnumerable<ExpenseDto>>> GetByCarId(int carId)
    {
        var expenses = await _expenseService.GetByCarIdAsync(carId);

        return Ok(expenses);
    }

    [HttpPost]
    public async Task<ActionResult<ExpenseDto>> Create(ExpenseDto expenseDto)
    {
        var createdExpense = await _expenseService.CreateAsync(expenseDto);

        if (createdExpense == null)
        {
            return NotFound();
        }

        return CreatedAtAction(
            nameof(GetById),
            new { id = createdExpense.Id },
            createdExpense);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, ExpenseDto expenseDto)
    {
        var updated = await _expenseService.UpdateAsync(id, expenseDto);

        if (!updated)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _expenseService.DeleteAsync(id);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}
