using McQueenMotors.Application.DTOs;
using McQueenMotors.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace McQueenMotors.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class SaleController : ControllerBase
{
    private readonly ISaleService _saleService;

    public SaleController(ISaleService saleService)
    {
        _saleService = saleService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<SaleDto>>> GetAll()
    {
        var sales = await _saleService.GetAllAsync();

        return Ok(sales);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<SaleDto>> GetById(int id)
    {
        var sale = await _saleService.GetByIdAsync(id);

        if (sale == null)
        {
            return NotFound();
        }

        return Ok(sale);
    }

    [HttpGet("car/{carId}")]
    public async Task<ActionResult<SaleDto>> GetByCarId(int carId)
    {
        var sale = await _saleService.GetByCarIdAsync(carId);

        if (sale == null)
        {
            return NotFound();
        }

        return Ok(sale);
    }

    [HttpPost]
    public async Task<ActionResult<SaleDto>> Create(SaleDto saleDto)
    {
        var createdSale = await _saleService.CreateAsync(saleDto);

        if (createdSale == null)
        {
            return BadRequest();
        }

        return CreatedAtAction(
            nameof(GetById),
            new { id = createdSale.Id },
            createdSale);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, SaleDto saleDto)
    {
        var updated = await _saleService.UpdateAsync(id, saleDto);

        if (!updated)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _saleService.DeleteAsync(id);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}