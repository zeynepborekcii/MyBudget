using MyBudget.Domain.Enums;

namespace MyBudget.Application.Features.Analytics.DTOs;

public class RecentTransactionDto
{
    public Guid Id { get; set; }
    public decimal Amount { get; set; }
    public Currency Currency { get; set; }
    public DateTime TransactionDate { get; set; }
    public TransactionType Type { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string CategoryIconCode { get; set; } = string.Empty;
    public string CategoryColorHex { get; set; } = string.Empty;
}
