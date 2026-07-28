using MediatR;
using Microsoft.EntityFrameworkCore;
using MyBudget.Application.Common.Pagination;
using MyBudget.Application.Features.Transactions.DTOs;
using MyBudget.Application.Interfaces.Context;
using MyBudget.Domain.Enums;

namespace MyBudget.Application.Features.Transactions.Queries.GetTransactions;

public class GetTransactionsQueryHandler : IRequestHandler<GetTransactionsQuery, PagedResult<TransactionDto>>
{
    private readonly IApplicationDbContext _context;

    public GetTransactionsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<TransactionDto>> Handle(GetTransactionsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Transactions
            .AsNoTracking()
            .Include(t => t.Category)
            .Where(t => t.UserId == request.UserId);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var searchStr = request.Search.ToLower();
            query = query.Where(t => 
                (t.Note != null && t.Note.ToLower().Contains(searchStr)) || 
                (t.Category.Name != null && t.Category.Name.ToLower().Contains(searchStr)) ||
                t.Amount.Amount.ToString().Contains(searchStr));
        }

        DateTime? filterStartDate = request.StartDate;
        DateTime? filterEndDate = request.EndDate;

        if (request.DatePreset.HasValue && request.DatePreset.Value != DatePreset.Custom)
        {
            var now = DateTime.UtcNow;
            var today = now.Date;

            switch (request.DatePreset.Value)
            {
                case DatePreset.Yesterday:
                    filterStartDate = today.AddDays(-1);
                    filterEndDate = today.AddDays(-1).AddTicks(TimeSpan.TicksPerDay - 1);
                    break;
                case DatePreset.Today:
                    filterStartDate = today;
                    filterEndDate = today.AddTicks(TimeSpan.TicksPerDay - 1);
                    break;
                case DatePreset.ThisWeek:
                    int diff = (7 + (today.DayOfWeek - DayOfWeek.Monday)) % 7;
                    filterStartDate = today.AddDays(-1 * diff);
                    filterEndDate = filterStartDate.Value.AddDays(7).AddTicks(-1);
                    break;
                case DatePreset.ThisMonth:
                    filterStartDate = new DateTime(today.Year, today.Month, 1, 0, 0, 0, DateTimeKind.Utc);
                    filterEndDate = filterStartDate.Value.AddMonths(1).AddTicks(-1);
                    break;
                case DatePreset.Last7Days:
                    filterStartDate = today.AddDays(-7);
                    filterEndDate = today.AddTicks(TimeSpan.TicksPerDay - 1);
                    break;
                case DatePreset.Last30Days:
                    filterStartDate = today.AddDays(-30);
                    filterEndDate = today.AddTicks(TimeSpan.TicksPerDay - 1);
                    break;
                case DatePreset.LastMonth:
                    var firstDayOfThisMonth = new DateTime(today.Year, today.Month, 1, 0, 0, 0, DateTimeKind.Utc);
                    filterStartDate = firstDayOfThisMonth.AddMonths(-1);
                    filterEndDate = firstDayOfThisMonth.AddTicks(-1);
                    break;
                case DatePreset.ThisYear:
                    filterStartDate = new DateTime(today.Year, 1, 1, 0, 0, 0, DateTimeKind.Utc);
                    filterEndDate = filterStartDate.Value.AddYears(1).AddTicks(-1);
                    break;
            }
        }

        if (filterStartDate.HasValue)
        {
            query = query.Where(t => t.TransactionDate >= filterStartDate.Value);
        }

        if (filterEndDate.HasValue)
        {
            query = query.Where(t => t.TransactionDate <= filterEndDate.Value);
        }

        if (request.MinAmount.HasValue)
        {
            query = query.Where(t => t.Amount.Amount >= request.MinAmount.Value);
        }

        if (request.MaxAmount.HasValue)
        {
            query = query.Where(t => t.Amount.Amount <= request.MaxAmount.Value);
        }

        if (request.CategoryId.HasValue)
        {
            query = query.Where(t => t.CategoryId == request.CategoryId.Value);
        }

        if (request.Type.HasValue)
        {
            query = query.Where(t => t.Type == request.Type.Value);
        }

        var sortBy = request.SortBy ?? TransactionSortBy.Date;
        var sortDir = request.SortDirection ?? SortDirection.Descending;

        if (sortDir == SortDirection.Ascending)
        {
            query = sortBy switch
            {
                TransactionSortBy.Amount => query.OrderBy(t => t.Amount.Amount),
                TransactionSortBy.Category => query.OrderBy(t => t.Category.Name),
                TransactionSortBy.Type => query.OrderBy(t => t.Type),
                _ => query.OrderBy(t => t.TransactionDate)
            };
        }
        else
        {
            query = sortBy switch
            {
                TransactionSortBy.Amount => query.OrderByDescending(t => t.Amount.Amount),
                TransactionSortBy.Category => query.OrderByDescending(t => t.Category.Name),
                TransactionSortBy.Type => query.OrderByDescending(t => t.Type),
                _ => query.OrderByDescending(t => t.TransactionDate)
            };
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var transactions = await query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(t => new TransactionDto
            {
                Id = t.Id,
                CategoryId = t.CategoryId,
                CategoryName = t.Category.Name,
                CategoryIconCode = t.Category.IconCode,
                CategoryColorHex = t.Category.ColorHex,
                Amount = t.Amount.Amount,
                Currency = t.Amount.Currency,
                Type = t.Type,
                TransactionDate = t.TransactionDate,
                ReceiptImageId = t.ReceiptImageId,
                Note = t.Note
            })
            .ToListAsync(cancellationToken);

        return new PagedResult<TransactionDto>(transactions, totalCount, request.PageNumber, request.PageSize);
    }
}
