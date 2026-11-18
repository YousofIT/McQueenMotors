
using McQueenMotors.Domain.Entities;

namespace McQueenMotors.Application.Interfaces;

public interface ISaleRepository
{
    Task<IEnumerable<Sale>> GetAllAsync();
    Task<Sale?> GetByIdAsync(int id);
    Task<Sale?> GetByCarIdAsync(int carId);
    Task AddAsync(Sale sale);
    Task UpdateAsync(Sale sale);
    Task DeleteAsync(Sale sale);
}
