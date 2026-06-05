namespace ExpenseTracker.Application.DTOs.Expenses;

public class ExpenseResponse
{
    public Guid Id { get; set; }

    public string Description { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public DateTime ExpenseDate { get; set; }
}