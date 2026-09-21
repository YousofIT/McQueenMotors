using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using McQueenMotors.Application.DTOs;
using McQueenMotors.Application.Interfaces;
using McQueenMotors.Domain.Entities;
using McQueenMotors.Domain.Enums;

namespace McQueenMotors.Application.Services;

public class SaleService : ISaleService
{
    private readonly ISaleRepository _saleRepository;
    private readonly ICarRepository _carRepository;

    public SaleService(
        ISaleRepository saleRepository,
        ICarRepository carRepository)
    {
        _saleRepository = saleRepository;
        _carRepository = carRepository;
    }

    public async Task<IEnumerable<SaleDto>> GetAllAsync()
    {
        var sales = await _saleRepository.GetAllAsync();

        return sales.Select(MapToDto);
    }

    public async Task<SaleDto?> GetByIdAsync(int id)
    {
        var sale = await _saleRepository.GetByIdAsync(id);

        if (sale == null)
        {
            return null;
        }

        return MapToDto(sale);
    }

    public async Task<SaleDto?> GetByCarIdAsync(int carId)
    {
        var sale = await _saleRepository.GetByCarIdAsync(carId);

        if (sale == null)
        {
            return null;
        }

        return MapToDto(sale);
    }

    public async Task<SaleDto?> CreateAsync(SaleDto saleDto)
    {
        var car = await _carRepository.GetByIdAsync(saleDto.CarId);

        if (car == null)
        {
            return null;
        }

        var existingSale = await _saleRepository.GetByCarIdAsync(saleDto.CarId);

        if (existingSale != null || car.Status == CarStatus.Sold)
        {
            return null;
        }

        var totalExpenses = car.Expenses.Sum(expense => expense.Amount);
        var totalCost = car.PurchasePrice + totalExpenses;
        var profit = saleDto.SalePrice - totalCost;

        var sale = new Sale
        {
            CarId = saleDto.CarId,
            SalePrice = saleDto.SalePrice,
            SaleDate = saleDto.SaleDate,
            Profit = profit
        };

        await _saleRepository.AddAsync(sale);

        car.Status = CarStatus.Sold;
        await _carRepository.UpdateAsync(car);

        return MapToDto(sale);
    }

    public async Task<bool> UpdateAsync(int id, SaleDto saleDto)
    {
        var sale = await _saleRepository.GetByIdAsync(id);

        if (sale == null)
        {
            return false;
        }

        var car = await _carRepository.GetByIdAsync(sale.CarId);

        if (car == null)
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

        if (sale == null)
        {
            return false;
        }

        var car = await _carRepository.GetByIdAsync(sale.CarId);

        await _saleRepository.DeleteAsync(sale);

        if (car != null)
        {
            car.Status = CarStatus.InStock;
            await _carRepository.UpdateAsync(car);
        }

        return true;
    }

    private static SaleDto MapToDto(Sale sale)
    {
        return new SaleDto
        {
            Id = sale.Id,
            CarId = sale.CarId,
            SalePrice = sale.SalePrice,
            SaleDate = sale.SaleDate,
            Profit = sale.Profit
        };
    }
}