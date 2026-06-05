using ExpenseTracker.Domain.Entities;

namespace ExpenseTracker.Application.Repositories;

public interface IExpenseRepository
{
    Task<IEnumerable<Expense>> GetAllByUserIdAsync(Guid userId);

    Task<Expense?> GetByIdAsync(Guid id);

    Task CreateAsync(Expense expense);

    Task UpdateAsync(Expense expense);

    Task DeleteAsync(Guid id);
}