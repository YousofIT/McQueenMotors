using McQueenMotors.Application.DTOs;
using McQueenMotors.Application.Interfaces;
using McQueenMotors.Domain.Entities;
using McQueenMotors.Domain.Enums;

namespace McQueenMotors.Application.Services;

public class CarService : ICarService
{
    private readonly ICarRepository _carRepository;
    private readonly IFileStorageService _fileStorageService;

    public CarService(
        ICarRepository carRepository,
        IFileStorageService fileStorageService)
    {
        _carRepository = carRepository;
        _fileStorageService = fileStorageService;
    }

    public async Task<IEnumerable<CarDto>> GetAllAsync()
    {
        var cars = await _carRepository.GetAllAsync();

        return cars.Select(MapToDto);
    }

    public async Task<CarDto?> GetByIdAsync(int id)
    {
        var car = await _carRepository.GetByIdAsync(id);

        if (car == null)
        {
            return null;
        }

        return MapToDto(car);
    }

    public async Task<CarDto> CreateAsync(CarDto carDto)
    {
        var car = new Car
        {
            RegistrationNumber = carDto.RegistrationNumber,
            Vin = carDto.Vin,
            Brand = carDto.Brand,
            Model = carDto.Model,
            Year = carDto.Year,
            Mileage = carDto.Mileage,
            FuelType = carDto.FuelType,
            Transmission = carDto.Transmission,
            Color = carDto.Color,
            NumberOfDoors = carDto.NumberOfDoors,
            PurchasePrice = carDto.PurchasePrice,
            ListingPrice = carDto.ListingPrice,

            // En bil må ikke oprettes direkte som solgt.
            // Sold sættes kun gennem SaleService.
            Status = carDto.Status == CarStatus.Sold
                ? CarStatus.InStock
                : carDto.Status,

            Description = carDto.Description,
            ImagePath = carDto.ImagePath
        };

        await _carRepository.AddAsync(car);

        return MapToDto(car);
    }

    public async Task<bool> UpdateAsync(
        int id,
        CarDto carDto)
    {
        var car = await _carRepository.GetByIdAsync(id);

        if (car == null)
        {
            return false;
        }

        // En solgt bil må ikke redigeres.
        if (car.Status == CarStatus.Sold)
        {
            return false;
        }

        car.RegistrationNumber = carDto.RegistrationNumber;
        car.Vin = carDto.Vin;
        car.Brand = carDto.Brand;
        car.Model = carDto.Model;
        car.Year = carDto.Year;
        car.Mileage = carDto.Mileage;
        car.FuelType = carDto.FuelType;
        car.Transmission = carDto.Transmission;
        car.Color = carDto.Color;
        car.NumberOfDoors = carDto.NumberOfDoors;
        car.PurchasePrice = carDto.PurchasePrice;
        car.ListingPrice = carDto.ListingPrice;

        // Sold må heller ikke sættes gennem almindelig redigering.
        // Det sker kun gennem SaleService.
        if (carDto.Status != CarStatus.Sold)
        {
            car.Status = carDto.Status;
        }

        car.Description = carDto.Description;
        car.ImagePath = carDto.ImagePath;

        await _carRepository.UpdateAsync(car);

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var car = await _carRepository.GetByIdAsync(id);

        if (car == null)
        {
            return false;
        }

        await _carRepository.DeleteAsync(car);

        return true;
    }

    public async Task<string?> UploadImageAsync(
        int carId,
        Stream fileStream,
        string fileName)
    {
        var car = await _carRepository.GetByIdAsync(carId);

        if (car == null)
        {
            return null;
        }

        // En solgt bil må ikke ændres efter salget.
        if (car.Status == CarStatus.Sold)
        {
            return null;
        }

        var imagePath =
            await _fileStorageService.SaveCarImageAsync(
                fileStream,
                fileName);

        car.ImagePath = imagePath;

        await _carRepository.UpdateAsync(car);

        return imagePath;
    }

    private static CarDto MapToDto(Car car)
    {
        var totalExpenses =
            car.Expenses.Sum(expense => expense.Amount);

        var totalCost =
            car.PurchasePrice + totalExpenses;

        return new CarDto
        {
            Id = car.Id,
            RegistrationNumber = car.RegistrationNumber,
            Vin = car.Vin,
            Brand = car.Brand,
            Model = car.Model,
            Year = car.Year,
            Mileage = car.Mileage,
            FuelType = car.FuelType,
            Transmission = car.Transmission,
            Color = car.Color,
            NumberOfDoors = car.NumberOfDoors,
            PurchasePrice = car.PurchasePrice,
            ListingPrice = car.ListingPrice,
            Status = car.Status,
            Description = car.Description,
            ImagePath = car.ImagePath,
            TotalCost = totalCost
        };
    }
}