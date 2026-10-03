using McQueenMotors.Application.DTOs;
using McQueenMotors.Application.Interfaces;
using McQueenMotors.Application.Services;
using McQueenMotors.Domain.Entities;
using McQueenMotors.Domain.Enums;
using Moq;
using Xunit;

namespace McQueenMotors.Application.Tests;

public class CarServiceTests
{
    [Fact]
    public async Task GetByIdAsync_CarExists_CalculatesCorrectTotalCost()
    {
        // Arrange
        var carRepositoryMock = new Mock<ICarRepository>();
        var fileStorageServiceMock = new Mock<IFileStorageService>();

        var car = new Car
        {
            Id = 1,
            RegistrationNumber = "OP12345",
            Brand = "BMW",
            Model = "320i",
            PurchasePrice = 50000,
            Status = CarStatus.InStock,
            Expenses = new List<Expense>
            {
                new Expense
                {
                    Amount = 3000
                },
                new Expense
                {
                    Amount = 2000
                }
            }
        };

        carRepositoryMock
            .Setup(repository => repository.GetByIdAsync(1))
            .ReturnsAsync(car);

        var carService = new CarService(
            carRepositoryMock.Object,
            fileStorageServiceMock.Object);

        // Act
        var result = await carService.GetByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(55000, result.TotalCost);
    }

    [Fact]
    public async Task UpdateAsync_StatusSold_DoesNotSetCarToSold()
    {
        // Arrange
        var carRepositoryMock = new Mock<ICarRepository>();
        var fileStorageServiceMock = new Mock<IFileStorageService>();

        var car = new Car
        {
            Id = 1,
            RegistrationNumber = "IJ12345",
            Brand = "BMW",
            Model = "320i",
            Status = CarStatus.InStock
        };

        carRepositoryMock
            .Setup(repository => repository.GetByIdAsync(1))
            .ReturnsAsync(car);

        var carService = new CarService(
            carRepositoryMock.Object,
            fileStorageServiceMock.Object);

        var carDto = new CarDto
        {
            RegistrationNumber = "IJ12345",
            Brand = "BMW",
            Model = "320i",
            Status = CarStatus.Sold
        };

        // Act
        var result = await carService.UpdateAsync(1, carDto);

        // Assert
        Assert.True(result);
        Assert.Equal(CarStatus.InStock, car.Status);

        carRepositoryMock.Verify(
            repository => repository.UpdateAsync(car),
            Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_CurrentCarIsSold_ReturnsFalse()
    {
        // Arrange
        var carRepositoryMock = new Mock<ICarRepository>();
        var fileStorageServiceMock = new Mock<IFileStorageService>();

        var car = new Car
        {
            Id = 1,
            RegistrationNumber = "EF12345",
            Brand = "Audi",
            Model = "A4",
            Status = CarStatus.Sold
        };

        carRepositoryMock
            .Setup(repository => repository.GetByIdAsync(1))
            .ReturnsAsync(car);

        var carService = new CarService(
            carRepositoryMock.Object,
            fileStorageServiceMock.Object);

        var carDto = new CarDto
        {
            Brand = "Mercedes",
            Model = "C200"
        };

        // Act
        var result = await carService.UpdateAsync(1, carDto);

        // Assert
        Assert.False(result);

        carRepositoryMock.Verify(
            repository => repository.UpdateAsync(It.IsAny<Car>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateAsync_StatusSold_ChangesStatusToInStock()
    {
        // Arrange
        var carRepositoryMock = new Mock<ICarRepository>();
        var fileStorageServiceMock = new Mock<IFileStorageService>();

        var carService = new CarService(
            carRepositoryMock.Object,
            fileStorageServiceMock.Object);

        var carDto = new CarDto
        {
            RegistrationNumber = "AB12345",
            Brand = "Toyota",
            Model = "Corolla",
            Year = 2020,
            PurchasePrice = 50000,
            ListingPrice = 65000,
            Status = CarStatus.Sold
        };

        // Act
        var result = await carService.CreateAsync(carDto);

        // Assert
        Assert.Equal(CarStatus.InStock, result.Status);

        carRepositoryMock.Verify(
            repository => repository.AddAsync(It.IsAny<Car>()),
            Times.Once);
    }

    [Fact]
    public async Task UploadImageAsync_SoldCar_ReturnsNull()
    {
        // Arrange
        var carRepositoryMock = new Mock<ICarRepository>();
        var fileStorageServiceMock = new Mock<IFileStorageService>();

        var car = new Car
        {
            Id = 1,
            RegistrationNumber = "KL12345",
            Brand = "Mercedes",
            Model = "C200",
            Status = CarStatus.Sold
        };

        carRepositoryMock
            .Setup(repository => repository.GetByIdAsync(1))
            .ReturnsAsync(car);

        var carService = new CarService(
            carRepositoryMock.Object,
            fileStorageServiceMock.Object);

        using var stream = new MemoryStream();

        // Act
        var result = await carService.UploadImageAsync(
            1,
            stream,
            "car.jpg");

        // Assert
        Assert.Null(result);

        fileStorageServiceMock.Verify(
            service => service.SaveCarImageAsync(
                It.IsAny<Stream>(),
                It.IsAny<string>()),
            Times.Never);

        carRepositoryMock.Verify(
            repository => repository.UpdateAsync(It.IsAny<Car>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_ValidCar_UpdatesSuccessfully()
    {
        // Arrange
        var carRepositoryMock = new Mock<ICarRepository>();
        var fileStorageServiceMock = new Mock<IFileStorageService>();

        var car = new Car
        {
            Id = 1,
            RegistrationNumber = "GH12345",
            Brand = "Toyota",
            Model = "Corolla",
            Year = 2020,
            PurchasePrice = 50000,
            ListingPrice = 65000,
            Status = CarStatus.InStock
        };

        carRepositoryMock
            .Setup(repository => repository.GetByIdAsync(1))
            .ReturnsAsync(car);

        var carService = new CarService(
            carRepositoryMock.Object,
            fileStorageServiceMock.Object);

        var carDto = new CarDto
        {
            RegistrationNumber = "GH12345",
            Brand = "Toyota",
            Model = "Camry",
            Year = 2021,
            PurchasePrice = 55000,
            ListingPrice = 70000,
            Status = CarStatus.Reserved
        };

        // Act
        var result = await carService.UpdateAsync(1, carDto);

        // Assert
        Assert.True(result);
        Assert.Equal("Camry", car.Model);
        Assert.Equal(2021, car.Year);
        Assert.Equal(55000, car.PurchasePrice);
        Assert.Equal(70000, car.ListingPrice);
        Assert.Equal(CarStatus.Reserved, car.Status);

        carRepositoryMock.Verify(
            repository => repository.UpdateAsync(car),
            Times.Once);
    }

    [Fact]
    public async Task CreateAsync_NonSoldStatus_PreservesStatus()
    {
        // Arrange
        var carRepositoryMock = new Mock<ICarRepository>();
        var fileStorageServiceMock = new Mock<IFileStorageService>();

        var carService = new CarService(
            carRepositoryMock.Object,
            fileStorageServiceMock.Object);

        var carDto = new CarDto
        {
            RegistrationNumber = "CD67890",
            Brand = "BMW",
            Model = "320i",
            Year = 2021,
            PurchasePrice = 80000,
            ListingPrice = 100000,
            Status = CarStatus.Reserved
        };

        // Act
        var result = await carService.CreateAsync(carDto);

        // Assert
        Assert.Equal(CarStatus.Reserved, result.Status);

        carRepositoryMock.Verify(
            repository => repository.AddAsync(It.IsAny<Car>()),
            Times.Once);
    }

    [Fact]
    public async Task UploadImageAsync_ValidCar_SavesImageAndUpdatesCar()
    {
        // Arrange
        var carRepositoryMock = new Mock<ICarRepository>();
        var fileStorageServiceMock = new Mock<IFileStorageService>();

        var car = new Car
        {
            Id = 1,
            RegistrationNumber = "MN12345",
            Brand = "Toyota",
            Model = "Corolla",
            Status = CarStatus.InStock
        };

        carRepositoryMock
            .Setup(repository => repository.GetByIdAsync(1))
            .ReturnsAsync(car);

        fileStorageServiceMock
            .Setup(service => service.SaveCarImageAsync(
                It.IsAny<Stream>(),
                "car.jpg"))
            .ReturnsAsync("/images/cars/car.jpg");

        var carService = new CarService(
            carRepositoryMock.Object,
            fileStorageServiceMock.Object);

        using var stream = new MemoryStream();

        // Act
        var result = await carService.UploadImageAsync(
            1,
            stream,
            "car.jpg");

        // Assert
        Assert.Equal("/images/cars/car.jpg", result);
        Assert.Equal("/images/cars/car.jpg", car.ImagePath);

        fileStorageServiceMock.Verify(
            service => service.SaveCarImageAsync(
                It.IsAny<Stream>(),
                "car.jpg"),
            Times.Once);

        carRepositoryMock.Verify(
            repository => repository.UpdateAsync(car),
            Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_SoldCar_DeletesSuccessfully()
    {
        // Arrange
        var carRepositoryMock = new Mock<ICarRepository>();
        var fileStorageServiceMock = new Mock<IFileStorageService>();

        var car = new Car
        {
            Id = 1,
            RegistrationNumber = "QR12345",
            Brand = "Audi",
            Model = "A4",
            Status = CarStatus.Sold
        };

        carRepositoryMock
            .Setup(repository => repository.GetByIdAsync(1))
            .ReturnsAsync(car);

        var carService = new CarService(
            carRepositoryMock.Object,
            fileStorageServiceMock.Object);

        // Act
        var result = await carService.DeleteAsync(1);

        // Assert
        Assert.True(result);

        carRepositoryMock.Verify(
            repository => repository.DeleteAsync(car),
            Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_CarDoesNotExist_ReturnsFalse()
    {
        // Arrange
        var carRepositoryMock = new Mock<ICarRepository>();
        var fileStorageServiceMock = new Mock<IFileStorageService>();

        carRepositoryMock
            .Setup(repository => repository.GetByIdAsync(1))
            .ReturnsAsync((Car?)null);

        var carService = new CarService(
            carRepositoryMock.Object,
            fileStorageServiceMock.Object);

        var carDto = new CarDto();

        // Act
        var result = await carService.UpdateAsync(1, carDto);

        // Assert
        Assert.False(result);

        carRepositoryMock.Verify(
            repository => repository.UpdateAsync(It.IsAny<Car>()),
            Times.Never);
    }

    [Fact]
    public async Task UploadImageAsync_CarDoesNotExist_ReturnsNull()
    {
        // Arrange
        var carRepositoryMock = new Mock<ICarRepository>();
        var fileStorageServiceMock = new Mock<IFileStorageService>();

        carRepositoryMock
            .Setup(repository => repository.GetByIdAsync(1))
            .ReturnsAsync((Car?)null);

        var carService = new CarService(
            carRepositoryMock.Object,
            fileStorageServiceMock.Object);

        using var stream = new MemoryStream();

        // Act
        var result = await carService.UploadImageAsync(
            1,
            stream,
            "car.jpg");

        // Assert
        Assert.Null(result);

        fileStorageServiceMock.Verify(
            service => service.SaveCarImageAsync(
                It.IsAny<Stream>(),
                It.IsAny<string>()),
            Times.Never);
    }

    [Fact]
    public async Task GetByIdAsync_CarDoesNotExist_ReturnsNull()
    {
        // Arrange
        var carRepositoryMock = new Mock<ICarRepository>();
        var fileStorageServiceMock = new Mock<IFileStorageService>();

        carRepositoryMock
            .Setup(repository => repository.GetByIdAsync(1))
            .ReturnsAsync((Car?)null);

        var carService = new CarService(
            carRepositoryMock.Object,
            fileStorageServiceMock.Object);

        // Act
        var result = await carService.GetByIdAsync(1);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task DeleteAsync_CarDoesNotExist_ReturnsFalse()
    {
        // Arrange
        var carRepositoryMock = new Mock<ICarRepository>();
        var fileStorageServiceMock = new Mock<IFileStorageService>();

        carRepositoryMock
            .Setup(repository => repository.GetByIdAsync(1))
            .ReturnsAsync((Car?)null);

        var carService = new CarService(
            carRepositoryMock.Object,
            fileStorageServiceMock.Object);

        // Act
        var result = await carService.DeleteAsync(1);

        // Assert
        Assert.False(result);

        carRepositoryMock.Verify(
            repository => repository.DeleteAsync(It.IsAny<Car>()),
            Times.Never);
    }
}