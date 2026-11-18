
using McQueenMotors.Application.DTOs;
using McQueenMotors.Application.Interfaces;
using McQueenMotors.Domain.Entities;
using McQueenMotors.Domain.Enums;

namespace McQueenMotors.Application.Services;

public class SaleService : ISaleService
{
    private readonly ISaleRepository _saleRepository;
    private readonly ICarRepository _carRepository;
    private readonly IIdentityService _identityService;

    public SaleService(
        ISaleRepository saleRepository,
        ICarRepository carRepository,
        IIdentityService identityService)
    {
        _saleRepository = saleRepository;
        _carRepository = carRepository;
        _identityService = identityService;
    }

    public async Task<IEnumerable<SaleDto>> GetAllAsync()
    {
        var sales = await _saleRepository.GetAllAsync();

        return sales.Select(MapToDto);
    }

    public async Task<SaleDto?> GetByIdAsync(int id)
    {
        var sale = await _saleRepository.GetByIdAsync(id);

        return sale is null ? null : MapToDto(sale);
    }

    public async Task<SaleDto?> GetByCarIdAsync(int carId)
    {
        var sale = await _saleRepository.GetByCarIdAsync(carId);

        return sale is null ? null : MapToDto(sale);
    }

    public async Task<SaleDto?> CreateAsync(SaleDto saleDto)
    {
        if (string.IsNullOrWhiteSpace(saleDto.EmployeeId) ||
            !await _identityService.IsActiveEmployeeAsync(saleDto.EmployeeId))
        {
            return null;
        }

        var car = await _carRepository.GetByIdAsync(saleDto.CarId);

        if (car is null)
        {
            return null;
        }

        var existingSale = await _saleRepository.GetByCarIdAsync(saleDto.CarId);

        if (existingSale is not null || car.Status == CarStatus.Sold)
        {
            return null;
        }

        var totalExpenses = car.Expenses.Sum(expense => expense.Amount);
        var totalCost = car.PurchasePrice + totalExpenses;

        var sale = new Sale
        {
            CarId = saleDto.CarId,
            EmployeeId = saleDto.EmployeeId,
            SalePrice = saleDto.SalePrice,
            SaleDate = saleDto.SaleDate,
            Profit = saleDto.SalePrice - totalCost
        };

        car.Status = CarStatus.Sold;

        await _saleRepository.AddAsync(sale);

        return MapToDto(sale);
    }

    public async Task<bool> UpdateAsync(int id, SaleDto saleDto)
    {
        var sale = await _saleRepository.GetByIdAsync(id);

        if (sale is null)
        {
            return false;
        }

        var car = await _carRepository.GetByIdAsync(sale.CarId);

        if (car is null)
        {
            return false;
        }

        var totalExpenses = car.Expenses.Sum(expense => expense.Amount);
        var totalCost = car.PurchasePrice + totalExpenses;

        sale.SalePrice = saleDto.SalePrice;
        sale.SaleDate = saleDto.SaleDate;
        sale.Profit = saleDto.SalePrice - totalCost;

        await _saleRepository.UpdateAsync(sale);

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var sale = await _saleRepository.GetByIdAsync(id);

        if (sale is null)
        {
            return false;
        }

        var car = await _carRepository.GetByIdAsync(sale.CarId);

        if (car is not null)
        {
            car.Status = CarStatus.InStock;
        }

        await _saleRepository.DeleteAsync(sale);

        return true;
    }

    private static SaleDto MapToDto(Sale sale)
    {
        return new SaleDto
        {
            Id = sale.Id,
            CarId = sale.CarId,
            EmployeeId = sale.EmployeeId,
            SalePrice = sale.SalePrice,
            SaleDate = sale.SaleDate,
            Profit = sale.Profit
        };
    }
}
