using ExpenseTracker.Application.DTOs.Expenses;
using ExpenseTracker.Application.Repositories;
using ExpenseTracker.Domain.Entities;
using ExpenseTracker.Infrastructure.Persistence;

namespace ExpenseTracker.Infrastructure.Repositories;

public class ExpenseRepository : IExpenseRepository
{
    private readonly SqlConnectionFactory _connectionFactory;

    public ExpenseRepository(
        SqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<Expense>> GetAllByUserIdAsync(
        Guid userId)
    {
        var expenses = new List<Expense>();

        using var connection = _connectionFactory.Create();

        await connection.OpenAsync();

        var command = connection.CreateCommand();

        command.CommandText =
        """
        SELECT
            Id,
            Description,
            Amount,
            ExpenseDate,
            UserId
        FROM Expenses
        WHERE UserId = @UserId
        ORDER BY ExpenseDate DESC
        """;

        command.Parameters.AddWithValue("@UserId", userId);

        using var reader =
            await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            expenses.Add(new Expense
            {
                Id = reader.GetGuid(0),
                Description = reader.GetString(1),
                Amount = reader.GetDecimal(2),
                ExpenseDate = reader.GetDateTime(3),
                UserId = reader.GetGuid(4)
            });
        }

        return expenses;
    }

    public async Task<Expense?> GetByIdAsync(Guid id)
    {
        using var connection = _connectionFactory.Create();

        await connection.OpenAsync();

        var command = connection.CreateCommand();

        command.CommandText =
        """
        SELECT
            Id,
            Description,
            Amount,
            ExpenseDate,
            UserId
        FROM Expenses
        WHERE Id = @Id
        """;

        command.Parameters.AddWithValue("@Id", id);

        using var reader =
            await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return null;

        return new Expense
        {
            Id = reader.GetGuid(0),
            Description = reader.GetString(1),
            Amount = reader.GetDecimal(2),
            ExpenseDate = reader.GetDateTime(3),
            UserId = reader.GetGuid(4)
        };
    }

    public async Task CreateAsync(Expense expense)
    {
        using var connection = _connectionFactory.Create();

        await connection.OpenAsync();

        var command = connection.CreateCommand();

        command.CommandText =
        """
        INSERT INTO Expenses
        (
            Id,
            Description,
            Amount,
            ExpenseDate,
            UserId
        )
        VALUES
        (
            @Id,
            @Description,
            @Amount,
            @ExpenseDate,
            @UserId
        )
        """;

        command.Parameters.AddWithValue("@Id", expense.Id);
        command.Parameters.AddWithValue("@Description", expense.Description);
        command.Parameters.AddWithValue("@Amount", expense.Amount);
        command.Parameters.AddWithValue("@ExpenseDate", expense.ExpenseDate);
        command.Parameters.AddWithValue("@UserId", expense.UserId);

        await command.ExecuteNonQueryAsync();
    }

    public async Task UpdateAsync(Expense expense)
    {
        using var connection = _connectionFactory.Create();

        await connection.OpenAsync();

        var command = connection.CreateCommand();

        command.CommandText =
        """
        UPDATE Expenses
        SET
            Description = @Description,
            Amount = @Amount,
            ExpenseDate = @ExpenseDate
        WHERE Id = @Id
        """;

        command.Parameters.AddWithValue("@Id", expense.Id);
        command.Parameters.AddWithValue("@Description", expense.Description);
        command.Parameters.AddWithValue("@Amount", expense.Amount);
        command.Parameters.AddWithValue("@ExpenseDate", expense.ExpenseDate);

        await command.ExecuteNonQueryAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        using var connection = _connectionFactory.Create();

        await connection.OpenAsync();

        var command = connection.CreateCommand();

        command.CommandText =
        """
        DELETE FROM Expenses
        WHERE Id = @Id
        """;

        command.Parameters.AddWithValue("@Id", id);

        await command.ExecuteNonQueryAsync();
    }
}