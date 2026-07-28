using MediatR;
using Microsoft.EntityFrameworkCore;
using MyBudget.Application.Features.Analytics.DTOs;
using MyBudget.Application.Interfaces.Context;
using MyBudget.Domain.Enums;

namespace MyBudget.Application.Features.Analytics.Queries.GetDashboard;

public class GetDashboardQueryHandler : IRequestHandler<GetDashboardQuery, DashboardDto>
{
    private readonly IApplicationDbContext _context;

    public GetDashboardQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardDto> Handle(GetDashboardQuery request, CancellationToken cancellationToken)
    {
        // Get user base currency
        var userSettings = await _context.UserSettings
            .FirstOrDefaultAsync(x => x.UserId == request.UserId, cancellationToken);
        var baseCurrency = userSettings?.BaseCurrency ?? Currency.TRY;

        // Current month date range
        var now = DateTime.UtcNow;
        var startOfMonth = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var endOfMonth = startOfMonth.AddMonths(1).AddTicks(-1);

        // Fetch user transactions for the current month
        var monthlyTransactions = await _context.Transactions
            .Include(x => x.Category)
            .Where(x => x.UserId == request.UserId && 
                        x.TransactionDate >= startOfMonth && 
                        x.TransactionDate <= endOfMonth)
            .ToListAsync(cancellationToken);

        // Total Income & Expense (ignoring different currencies for V1, as requested)
        var totalIncome = monthlyTransactions
            .Where(x => x.Type == TransactionType.Income)
            .Sum(x => x.Amount.Amount);
            
        var totalExpense = monthlyTransactions
            .Where(x => x.Type == TransactionType.Expense)
            .Sum(x => x.Amount.Amount);

        var balance = totalIncome - totalExpense;
        var transactionCount = monthlyTransactions.Count;

        // Calculate Averages
        var daysInMonth = DateTime.DaysInMonth(now.Year, now.Month);
        var averageDailyExpense = daysInMonth > 0 ? totalExpense / daysInMonth : 0;
        var averageTransactionAmount = transactionCount > 0 ? monthlyTransactions.Sum(x => x.Amount.Amount) / transactionCount : 0;

        // Category Expense Summary
        var expenseTransactions = monthlyTransactions.Where(x => x.Type == TransactionType.Expense).ToList();
        
        var categorySummary = expenseTransactions
            .GroupBy(x => new { x.CategoryId, x.Category.Name, x.Category.ColorHex, x.Category.IconCode })
            .Select(g => new CategoryExpenseSummaryDto
            {
                CategoryId = g.Key.CategoryId,
                CategoryName = g.Key.Name,
                ColorHex = g.Key.ColorHex,
                IconCode = g.Key.IconCode,
                TotalAmount = g.Sum(x => x.Amount.Amount),
                Percentage = totalExpense > 0 ? Math.Round((g.Sum(x => x.Amount.Amount) / totalExpense) * 100, 2) : 0
            })
            .OrderByDescending(x => x.TotalAmount)
            .ToList();

        // Recent 5 Transactions (Overall)
        var recentTransactions = await _context.Transactions
            .Include(x => x.Category)
            .Where(x => x.UserId == request.UserId)
            .OrderByDescending(x => x.TransactionDate)
            .Take(5)
            .Select(x => new RecentTransactionDto
            {
                Id = x.Id,
                Amount = x.Amount.Amount,
                Currency = x.Amount.Currency,
                TransactionDate = x.TransactionDate,
                Type = x.Type,
                CategoryName = x.Category.Name,
                CategoryIconCode = x.Category.IconCode,
                CategoryColorHex = x.Category.ColorHex
            })
            .ToListAsync(cancellationToken);

        return new DashboardDto
        {
            TotalIncome = totalIncome,
            TotalExpense = totalExpense,
            Balance = balance,
            TransactionCount = transactionCount,
            AverageDailyExpense = averageDailyExpense,
            AverageTransactionAmount = averageTransactionAmount,
            Currency = baseCurrency,
            RecentTransactions = recentTransactions,
            CategoryExpenseSummary = categorySummary
        };
    }
}
