using MyBudget.Domain.Enums;

namespace MyBudget.Application.Features.Transactions.DTOs;

public class TransactionDto
{
    public Guid Id { get; set; }
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string CategoryIconCode { get; set; } = string.Empty;
    public string CategoryColorHex { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public Currency Currency { get; set; }
    public TransactionType Type { get; set; }
    public DateTime TransactionDate { get; set; }
    public string? ReceiptImageId { get; set; }
    public string? Note { get; set; }
}
