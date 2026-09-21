using McQueenMotors.Application.DTOs;
using McQueenMotors.Application.Interfaces;
using McQueenMotors.Domain.Entities;
using McQueenMotors.Domain.Enums;

namespace McQueenMotors.Application.Services;

public class ExpenseService : IExpenseService
{
    private readonly IExpenseRepository _expenseRepository;
    private readonly ICarRepository _carRepository;

    public ExpenseService(
        IExpenseRepository expenseRepository,
        ICarRepository carRepository)
    {
        _expenseRepository = expenseRepository;
        _carRepository = carRepository;
    }

    public async Task<IEnumerable<ExpenseDto>> GetAllAsync()
    {
        var expenses = await _expenseRepository.GetAllAsync();

        return expenses.Select(MapToDto);
    }

    public async Task<ExpenseDto?> GetByIdAsync(int id)
    {
        var expense = await _expenseRepository.GetByIdAsync(id);

        if (expense == null)
        {
            return null;
        }

        return MapToDto(expense);
    }

    public async Task<IEnumerable<ExpenseDto>> GetByCarIdAsync(int carId)
    {
        var expenses = await _expenseRepository.GetByCarIdAsync(carId);

        return expenses.Select(MapToDto);
    }

    public async Task<ExpenseDto?> CreateAsync(ExpenseDto expenseDto)
    {
        var car = await _carRepository.GetByIdAsync(expenseDto.CarId);

        if (car == null || car.Status == CarStatus.Sold)
        {
            return null;
        }

        var expense = new Expense
        {
            CarId = expenseDto.CarId,
            Amount = expenseDto.Amount,
            Type = expenseDto.Type,
            Date = expenseDto.Date,
            Supplier = expenseDto.Supplier,
            Description = expenseDto.Description
        };

        await _expenseRepository.AddAsync(expense);

        return MapToDto(expense);
    }

    public async Task<bool> UpdateAsync(
        int id,
        ExpenseDto expenseDto)
    {
        var expense = await _expenseRepository.GetByIdAsync(id);

        if (expense == null)
        {
            return false;
        }

        var currentCar =
            await _carRepository.GetByIdAsync(expense.CarId);

        if (currentCar == null ||
            currentCar.Status == CarStatus.Sold)
        {
            return false;
        }

        var targetCar =
            await _carRepository.GetByIdAsync(expenseDto.CarId);

        if (targetCar == null ||
            targetCar.Status == CarStatus.Sold)
        {
            return false;
        }

        expense.CarId = expenseDto.CarId;
        expense.Amount = expenseDto.Amount;
        expense.Type = expenseDto.Type;
        expense.Date = expenseDto.Date;
        expense.Supplier = expenseDto.Supplier;
        expense.Description = expenseDto.Description;

        await _expenseRepository.UpdateAsync(expense);

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var expense = await _expenseRepository.GetByIdAsync(id);

        if (expense == null)
        {
            return false;
        }

        var car = await _carRepository.GetByIdAsync(expense.CarId);

        if (car == null || car.Status == CarStatus.Sold)
        {
            return false;
        }

        await _expenseRepository.DeleteAsync(expense);

        return true;
    }

    private static ExpenseDto MapToDto(Expense expense)
    {
        return new ExpenseDto
        {
            Id = expense.Id,
            CarId = expense.CarId,
            Amount = expense.Amount,
            Type = expense.Type,
            Date = expense.Date,
            Supplier = expense.Supplier,
            Description = expense.Description
        };
    }
}