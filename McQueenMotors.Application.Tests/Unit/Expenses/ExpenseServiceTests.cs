using McQueenMotors.Application.DTOs;
using McQueenMotors.Application.Interfaces;
using McQueenMotors.Application.Services;
using McQueenMotors.Domain.Entities;
using McQueenMotors.Domain.Enums;
using Moq;

namespace McQueenMotors.Application.Tests.Unit.Expenses;

public class ExpenseServiceTests
{
    private readonly Mock<IExpenseRepository> _expenseRepositoryMock;
    private readonly Mock<ICarRepository> _carRepositoryMock;
    private readonly ExpenseService _expenseService;

    public ExpenseServiceTests()
    {
        _expenseRepositoryMock = new Mock<IExpenseRepository>();
        _carRepositoryMock = new Mock<ICarRepository>();

        _expenseService = new ExpenseService(
            _expenseRepositoryMock.Object,
            _carRepositoryMock.Object);
    }

    [Fact]
    // Tester at en omkostning bliver oprettet korrekt.
    public async Task CreateAsync_ValidExpense_SavesExpense()
    {
        var car = new Car { Id = 1, Status = CarStatus.InStock };
        var expenseDto = new ExpenseDto
        {
            CarId = 1,
            Amount = 3000m,
            Type = "Reparation"
        };

        _carRepositoryMock.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(car);

        var result = await _expenseService.CreateAsync(expenseDto);

        Assert.NotNull(result);
        Assert.Equal(3000m, result.Amount);

        _expenseRepositoryMock.Verify(
            r => r.AddAsync(It.IsAny<Expense>()), Times.Once);
    }

    [Fact]
    // Tester at en omkostning afvises, hvis bilen ikke findes.
    public async Task CreateAsync_CarDoesNotExist_ReturnsNull()
    {
        var expenseDto = new ExpenseDto { CarId = 1, Amount = 3000m };

        _carRepositoryMock.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync((Car?)null);

        var result = await _expenseService.CreateAsync(expenseDto);

        Assert.Null(result);
    }

    [Fact]
    // Tester at en omkostning ikke kan oprettes på en solgt bil.
    public async Task CreateAsync_CarIsSold_ReturnsNull()
    {
        var car = new Car { Id = 1, Status = CarStatus.Sold };
        var expenseDto = new ExpenseDto { CarId = 1, Amount = 3000m };

        _carRepositoryMock.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(car);

        var result = await _expenseService.CreateAsync(expenseDto);

        Assert.Null(result);
    }

    [Fact]
    // Tester at omkostninger for en bestemt bil kan hentes.
    public async Task GetByCarIdAsync_ExpensesExist_ReturnsExpenses()
    {
        var expenses = new List<Expense>
        {
            new Expense { Id = 1, CarId = 1, Amount = 3000m },
            new Expense { Id = 2, CarId = 1, Amount = 2000m }
        };

        _expenseRepositoryMock.Setup(r => r.GetByCarIdAsync(1))
            .ReturnsAsync(expenses);

        var result = await _expenseService.GetByCarIdAsync(1);

        Assert.Equal(2, result.Count());
        Assert.Equal(5000m, result.Sum(e => e.Amount));
    }

    [Fact]
    // Tester at en eksisterende omkostning kan redigeres.
    public async Task UpdateAsync_ValidExpense_UpdatesAmount()
    {
        var car = new Car { Id = 1, Status = CarStatus.InStock };
        var expense = new Expense { Id = 5, CarId = 1, Amount = 1000m };
        var expenseDto = new ExpenseDto { CarId = 1, Amount = 2500m };

        _expenseRepositoryMock.Setup(r => r.GetByIdAsync(5))
            .ReturnsAsync(expense);

        _carRepositoryMock.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(car);

        var result = await _expenseService.UpdateAsync(5, expenseDto);

        Assert.True(result);
        Assert.Equal(2500m, expense.Amount);

        _expenseRepositoryMock.Verify(
            r => r.UpdateAsync(expense), Times.Once);
    }

    [Fact]
    // Tester at en ukendt omkostning ikke kan redigeres.
    public async Task UpdateAsync_ExpenseDoesNotExist_ReturnsFalse()
    {
        var expenseDto = new ExpenseDto { CarId = 1, Amount = 2500m };

        _expenseRepositoryMock.Setup(r => r.GetByIdAsync(5))
            .ReturnsAsync((Expense?)null);

        var result = await _expenseService.UpdateAsync(5, expenseDto);

        Assert.False(result);
    }

    [Fact]
    // Tester at omkostninger på solgte biler ikke kan redigeres.
    public async Task UpdateAsync_CarIsSold_ReturnsFalse()
    {
        var car = new Car { Id = 1, Status = CarStatus.Sold };
        var expense = new Expense { Id = 5, CarId = 1, Amount = 1000m };
        var expenseDto = new ExpenseDto { CarId = 1, Amount = 2500m };

        _expenseRepositoryMock.Setup(r => r.GetByIdAsync(5))
            .ReturnsAsync(expense);

        _carRepositoryMock.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(car);

        var result = await _expenseService.UpdateAsync(5, expenseDto);

        Assert.False(result);
        Assert.Equal(1000m, expense.Amount);
    }

    [Fact]
    // Tester at en omkostning ikke kan flyttes til en solgt bil.
    public async Task UpdateAsync_TargetCarIsSold_ReturnsFalse()
    {
        var car1 = new Car { Id = 1, Status = CarStatus.InStock };
        var car2 = new Car { Id = 2, Status = CarStatus.Sold };
        var expense = new Expense { Id = 5, CarId = 1, Amount = 1000m };
        var expenseDto = new ExpenseDto { CarId = 2, Amount = 2500m };

        _expenseRepositoryMock.Setup(r => r.GetByIdAsync(5))
            .ReturnsAsync(expense);

        _carRepositoryMock.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(car1);

        _carRepositoryMock.Setup(r => r.GetByIdAsync(2))
            .ReturnsAsync(car2);

        var result = await _expenseService.UpdateAsync(5, expenseDto);

        Assert.False(result);
        Assert.Equal(1, expense.CarId);
    }

    [Fact]
    // Tester at en eksisterende omkostning kan slettes.
    public async Task DeleteAsync_ValidExpense_DeletesExpense()
    {
        var car = new Car { Id = 1, Status = CarStatus.InStock };
        var expense = new Expense { Id = 5, CarId = 1, Amount = 1000m };

        _expenseRepositoryMock.Setup(r => r.GetByIdAsync(5))
            .ReturnsAsync(expense);

        _carRepositoryMock.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(car);

        var result = await _expenseService.DeleteAsync(5);

        Assert.True(result);

        _expenseRepositoryMock.Verify(
            r => r.DeleteAsync(expense), Times.Once);
    }

    [Fact]
    // Tester at en ukendt omkostning ikke kan slettes.
    public async Task DeleteAsync_ExpenseDoesNotExist_ReturnsFalse()
    {
        _expenseRepositoryMock.Setup(r => r.GetByIdAsync(5))
            .ReturnsAsync((Expense?)null);

        var result = await _expenseService.DeleteAsync(5);

        Assert.False(result);
    }

    [Fact]
    // Tester at omkostninger på solgte biler ikke kan slettes.
    public async Task DeleteAsync_CarIsSold_ReturnsFalse()
    {
        var car = new Car { Id = 1, Status = CarStatus.Sold };
        var expense = new Expense { Id = 5, CarId = 1, Amount = 1000m };

        _expenseRepositoryMock.Setup(r => r.GetByIdAsync(5))
            .ReturnsAsync(expense);

        _carRepositoryMock.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(car);

        var result = await _expenseService.DeleteAsync(5);

        Assert.False(result);
    }
}
