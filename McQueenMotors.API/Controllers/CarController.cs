using McQueenMotors.Application.DTOs;
using McQueenMotors.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace McQueenMotors.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class CarController : ControllerBase
{
    private readonly ICarService _carService;

    public CarController(ICarService carService)
    {
        _carService = carService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CarDto>>> GetAll()
    {
        var cars = await _carService.GetAllAsync();

        return Ok(cars);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CarDto>> GetById(int id)
    {
        var car = await _carService.GetByIdAsync(id);

        if (car == null)
        {
            return NotFound();
        }

        return Ok(car);
    }

    [HttpPost]
    public async Task<ActionResult<CarDto>> Create(CarDto carDto)
    {
        var createdCar = await _carService.CreateAsync(carDto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = createdCar.Id },
            createdCar);
    }

    [HttpPost("{id}/image")]
    public async Task<ActionResult<string>> UploadImage(
    int id,
    IFormFile image)
    {
        if (image == null || image.Length == 0)
        {
            return BadRequest("Der er ikke valgt et billede.");
        }

        const long maxFileSize = 5 * 1024 * 1024;

        if (image.Length > maxFileSize)
        {
            return BadRequest(
                "Billedet må højst fylde 5 MB.");
        }

        var allowedExtensions = new[]
        {
        ".jpg",
        ".jpeg",
        ".png",
        ".webp"
    };

        var extension = Path.GetExtension(
            image.FileName).ToLowerInvariant();

        if (!allowedExtensions.Contains(extension))
        {
            return BadRequest(
                "Kun JPG, JPEG, PNG og WEBP er tilladt.");
        }

        await using var stream = image.OpenReadStream();

        var imagePath = await _carService.UploadImageAsync(
            id,
            stream,
            image.FileName);

        if (imagePath == null)
        {
            return NotFound();
        }

        return Ok(imagePath);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, CarDto carDto)
    {
        var updated = await _carService.UpdateAsync(id, carDto);

        if (!updated)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _carService.DeleteAsync(id);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}