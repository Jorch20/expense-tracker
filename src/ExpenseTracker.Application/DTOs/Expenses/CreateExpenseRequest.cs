using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Application.DTOs.Expenses;

public class CreateExpenseRequest
{
    [Required]
    [MaxLength(200)]
    public string Description { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue)]
    public decimal Amount { get; set; }

    [Required]
    public DateTime ExpenseDate { get; set; }
}