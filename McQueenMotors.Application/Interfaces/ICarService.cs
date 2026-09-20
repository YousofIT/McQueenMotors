using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using McQueenMotors.Application.DTOs;

namespace McQueenMotors.Application.Interfaces;

public interface ICarService
{
    Task<IEnumerable<CarDto>> GetAllAsync();

    Task<CarDto?> GetByIdAsync(int id);

    Task<CarDto> CreateAsync(CarDto carDto);

    Task<bool> UpdateAsync(int id, CarDto carDto);

    Task<bool> DeleteAsync(int id);

    Task<string?> UploadImageAsync(
    int carId,
    Stream fileStream,
    string fileName);
}