using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using McQueenMotors.Application.DTOs;

namespace McQueenMotors.Application.Interfaces;

public interface ISaleService
{
    Task<IEnumerable<SaleDto>> GetAllAsync();
    Task<SaleDto?> GetByIdAsync(int id);
    Task<SaleDto?> GetByCarIdAsync(int carId);
    Task<SaleDto?> CreateAsync(SaleDto saleDto);
    Task<bool> UpdateAsync(int id, SaleDto saleDto);
    Task<bool> DeleteAsync(int id);
}
