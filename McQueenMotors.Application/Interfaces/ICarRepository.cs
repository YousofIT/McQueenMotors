using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using McQueenMotors.Domain.Entities;

namespace McQueenMotors.Application.Interfaces;

public interface ICarRepository
{
    Task<IEnumerable<Car>> GetAllAsync();

    Task<Car?> GetByIdAsync(int id);

    Task AddAsync(Car car);

    Task UpdateAsync(Car car);

    Task DeleteAsync(Car car);
}