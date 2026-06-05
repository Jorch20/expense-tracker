using ExpenseTracker.Application.DTOs.Expenses;
using ExpenseTracker.Application.Interfaces;
using ExpenseTracker.Application.Repositories;
using ExpenseTracker.Domain.Entities;

namespace ExpenseTracker.Application.Services;

public class ExpenseService : IExpenseService
{
    private readonly IExpenseRepository _expenseRepository;

    public ExpenseService(
        IExpenseRepository expenseRepository)
    {
        _expenseRepository = expenseRepository;
    }


    public async Task<IEnumerable<ExpenseResponse>> GetAllAsync(
        Guid userId)
    {
        var expenses =
            await _expenseRepository.GetAllByUserIdAsync(userId);

        return expenses.Select(e => new ExpenseResponse
        {
            Id = e.Id,
            Description = e.Description,
            Amount = e.Amount,
            ExpenseDate = e.ExpenseDate
        });
    }

    public async Task<ExpenseResponse?> GetByIdAsync(
        Guid expenseId)
    {
        var expense =
            await _expenseRepository.GetByIdAsync(expenseId);

        if (expense is null)
            return null;

        return new ExpenseResponse
        {
            Id = expense.Id,
            Description = expense.Description,
            Amount = expense.Amount,
            ExpenseDate = expense.ExpenseDate
        };
    }

    public async Task CreateAsync(
        Guid userId,
        CreateExpenseRequest request)
    {
        if (request.Amount <= 0)
        {
            throw new ArgumentException(
                "Amount must be greater than zero.");
        }

        if (string.IsNullOrWhiteSpace(request.Description))
        {
            throw new ArgumentException(
                "Description is required.");
        }

        if (request.ExpenseDate > DateTime.UtcNow)
        {
            throw new ArgumentException(
                "Expense date cannot be in the future.");
        }

        var expense = new Expense
        {
            Id = Guid.NewGuid(),
            Description = request.Description,
            Amount = request.Amount,
            ExpenseDate = request.ExpenseDate,
            UserId = userId
        };

        await _expenseRepository.CreateAsync(expense);
    }

    public async Task UpdateAsync(
        Guid expenseId,
        Guid userId,
        UpdateExpenseRequest request)
    {
        if (request.Amount <= 0)
        {
            throw new ArgumentException(
                "Amount must be greater than zero.");
        }

        if (string.IsNullOrWhiteSpace(request.Description))
        {
            throw new ArgumentException(
                "Description is required.");
        }

        if (request.ExpenseDate > DateTime.UtcNow)
        {
            throw new ArgumentException(
                "Expense date cannot be in the future.");
        }

        var expense =
            await _expenseRepository.GetByIdAsync(expenseId);

        if (expense is null)
            throw new InvalidOperationException(
                "Expense not found.");

        if (expense.UserId != userId)
            throw new UnauthorizedAccessException();

        expense.Description = request.Description;
        expense.Amount = request.Amount;
        expense.ExpenseDate = request.ExpenseDate;

        await _expenseRepository.UpdateAsync(expense);
    }

    public async Task DeleteAsync(
        Guid expenseId,
        Guid userId)
    {
        var expense =
            await _expenseRepository.GetByIdAsync(expenseId);

        if (expense is null)
            throw new InvalidOperationException(
                "Expense not found.");

        if (expense.UserId != userId)
            throw new UnauthorizedAccessException();

        await _expenseRepository.DeleteAsync(expenseId);
    }
}