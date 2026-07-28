using MyBudget.Domain.Enums;

namespace MyBudget.Application.Features.Analytics.DTOs;

public class DashboardDto
{
    public decimal TotalIncome { get; set; }
    public decimal TotalExpense { get; set; }
    public decimal Balance { get; set; }
    public int TransactionCount { get; set; }
    public decimal AverageDailyExpense { get; set; }
    public decimal AverageTransactionAmount { get; set; }
    public Currency Currency { get; set; }
    
    public List<RecentTransactionDto> RecentTransactions { get; set; } = new();
    public List<CategoryExpenseSummaryDto> CategoryExpenseSummary { get; set; } = new();
}
