using ExpenseTracker.Application.DTOs.Expenses;
using ExpenseTracker.Application.Repositories;
using ExpenseTracker.Application.Services;
using ExpenseTracker.Domain.Entities;

using FluentAssertions;

using Moq;
using Xunit;

namespace ExpenseTracker.UnitTests.Services;

public class ExpenseServiceTests
{
    private readonly Mock<IExpenseRepository> _expenseRepository;

    private readonly ExpenseService _service;

    public ExpenseServiceTests()
    {
        _expenseRepository =
            new Mock<IExpenseRepository>();

        _service =
            new ExpenseService(
                _expenseRepository.Object);
    }

    [Fact]
    public async Task CreateExpense_ShouldPersistExpense()
    {
        var request =
            new CreateExpenseRequest
            {
                Description = "Coffee",
                Amount = 5,
                ExpenseDate = DateTime.UtcNow
            };

        await _service.CreateAsync(
            Guid.NewGuid(),
            request);

        _expenseRepository.Verify(
            x => x.CreateAsync(
                It.IsAny<Expense>()),
            Times.Once);
    }

    [Fact]
    public async Task GetAll_ShouldReturnExpenses()
    {
        var userId = Guid.NewGuid();

        _expenseRepository
            .Setup(x => x.GetAllByUserIdAsync(userId))
            .ReturnsAsync(
            [
                new Expense
                {
                    Id = Guid.NewGuid(),
                    Description = "Coffee",
                    Amount = 5
                }
            ]);

        var result =
            await _service.GetAllAsync(userId);

        result.Should().HaveCount(1);
    }

    [Fact]
    public async Task Update_WhenUserOwnsExpense_ShouldUpdate()
    {
        var userId = Guid.NewGuid();

        var expense = new Expense
        {
            Id = Guid.NewGuid(),
            UserId = userId
        };

        _expenseRepository
            .Setup(x => x.GetByIdAsync(expense.Id))
            .ReturnsAsync(expense);

        var request = new UpdateExpenseRequest
        {
            Description = "Updated",
            Amount = 10,
            ExpenseDate = DateTime.UtcNow
        };

        await _service.UpdateAsync(
            expense.Id,
            userId,
            request);

        _expenseRepository.Verify(
            x => x.UpdateAsync(It.IsAny<Expense>()),
            Times.Once);
    }

    [Fact]
    public async Task Update_WhenUserIsNotOwner_ShouldThrow()
    {
        var ownerId = Guid.NewGuid();

        var expense = new Expense
        {
            Id = Guid.NewGuid(),
            UserId = ownerId
        };

        _expenseRepository
            .Setup(x => x.GetByIdAsync(expense.Id))
            .ReturnsAsync(expense);

        var request = new UpdateExpenseRequest
        {
            Description = "Coffee",
            Amount = 10,
            ExpenseDate = DateTime.UtcNow
        };

        var action = async () =>
            await _service.UpdateAsync(
                expense.Id,
                Guid.NewGuid(),
                request);

        await action
            .Should()
            .ThrowAsync<UnauthorizedAccessException>();
    }

    [Fact]
    public async Task Delete_WhenUserOwnsExpense_ShouldDelete()
    {
        var userId = Guid.NewGuid();

        var expense = new Expense
        {
            Id = Guid.NewGuid(),
            UserId = userId
        };

        _expenseRepository
            .Setup(x => x.GetByIdAsync(expense.Id))
            .ReturnsAsync(expense);

        await _service.DeleteAsync(
            expense.Id,
            userId);

        _expenseRepository.Verify(
            x => x.DeleteAsync(expense.Id),
            Times.Once);
    }

    [Fact]
    public async Task Delete_WhenUserIsNotOwner_ShouldThrow()
    {
        var expense = new Expense
        {
            Id = Guid.NewGuid(),
            UserId = Guid.NewGuid()
        };

        _expenseRepository
            .Setup(x => x.GetByIdAsync(expense.Id))
            .ReturnsAsync(expense);

        var action = async () =>
            await _service.DeleteAsync(
                expense.Id,
                Guid.NewGuid());

        await action
            .Should()
            .ThrowAsync<UnauthorizedAccessException>();
    }

    [Fact]
    public async Task CreateExpense_WhenAmountIsZero_ShouldThrow()
    {
        var request = new CreateExpenseRequest
        {
            Description = "Coffee",
            Amount = 0,
            ExpenseDate = DateTime.UtcNow
        };

        var action = async () =>
            await _service.CreateAsync(
                Guid.NewGuid(),
                request);

        await action
            .Should()
            .ThrowAsync<ArgumentException>();
    }

    [Fact]
    public async Task CreateExpense_WhenAmountIsNegative_ShouldThrow()
    {
        var request = new CreateExpenseRequest
        {
            Description = "Coffee",
            Amount = -10,
            ExpenseDate = DateTime.UtcNow
        };

        var action = async () =>
            await _service.CreateAsync(
                Guid.NewGuid(),
                request);

        await action
            .Should()
            .ThrowAsync<ArgumentException>();
    }

    [Fact]
    public async Task CreateExpense_WhenDateIsInFuture_ShouldThrow()
    {
        var request = new CreateExpenseRequest
        {
            Description = "Coffee",
            Amount = 10,
            ExpenseDate = DateTime.UtcNow.AddDays(1)
        };

        var action = async () =>
            await _service.CreateAsync(
                Guid.NewGuid(),
                request);

        await action
            .Should()
            .ThrowAsync<ArgumentException>();
    }

    [Fact]
    public async Task CreateExpense_WhenDescriptionIsEmpty_ShouldThrow()
    {
        var request = new CreateExpenseRequest
        {
            Description = string.Empty,
            Amount = 10,
            ExpenseDate = DateTime.UtcNow
        };

        var action = async () =>
            await _service.CreateAsync(
                Guid.NewGuid(),
                request);

        await action
            .Should()
            .ThrowAsync<ArgumentException>();
    }

    [Fact]
    public async Task UpdateExpense_WhenAmountIsZero_ShouldThrow()
    {
        var action = async () =>
            await _service.UpdateAsync(
                Guid.NewGuid(),
                Guid.NewGuid(),
                new UpdateExpenseRequest
                {
                    Description = "Coffee",
                    Amount = 0,
                    ExpenseDate = DateTime.UtcNow
                });

        await action
            .Should()
            .ThrowAsync<ArgumentException>();
    }

    [Fact]
    public async Task UpdateExpense_WhenDateIsInFuture_ShouldThrow()
    {
        var action = async () =>
            await _service.UpdateAsync(
                Guid.NewGuid(),
                Guid.NewGuid(),
                new UpdateExpenseRequest
                {
                    Description = "Coffee",
                    Amount = 10,
                    ExpenseDate = DateTime.UtcNow.AddDays(1)
                });

        await action
            .Should()
            .ThrowAsync<ArgumentException>();
    }
}