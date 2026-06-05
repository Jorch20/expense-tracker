using ExpenseTracker.Application.DTOs.Expenses;

namespace ExpenseTracker.Application.Interfaces;

public interface IExpenseService
{
    Task<IEnumerable<ExpenseResponse>> GetAllAsync(Guid userId);

    Task<ExpenseResponse?> GetByIdAsync(Guid expenseId);

    Task CreateAsync(Guid userId, CreateExpenseRequest request);

    Task UpdateAsync(Guid expenseId, Guid userId, UpdateExpenseRequest request);

    Task DeleteAsync(Guid expenseId, Guid userId);
}