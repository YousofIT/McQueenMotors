using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using McQueenMotors.Application.DTOs;

namespace McQueenMotors.Application.Interfaces;

public interface IExpenseService
{
    Task<IEnumerable<ExpenseDto>> GetAllAsync();
    Task<ExpenseDto?> GetByIdAsync(int id);
    Task<IEnumerable<ExpenseDto>> GetByCarIdAsync(int carId);
    Task<ExpenseDto?> CreateAsync(ExpenseDto expenseDto);
    Task<bool> UpdateAsync(int id, ExpenseDto expenseDto);
    Task<bool> DeleteAsync(int id);
}