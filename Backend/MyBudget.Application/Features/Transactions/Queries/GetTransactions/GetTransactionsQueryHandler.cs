using MediatR;
using Microsoft.EntityFrameworkCore;
using MyBudget.Application.Features.Transactions.DTOs;
using MyBudget.Application.Interfaces.Context;

namespace MyBudget.Application.Features.Transactions.Queries.GetTransactions;

public class GetTransactionsQueryHandler : IRequestHandler<GetTransactionsQuery, List<TransactionDto>>
{
    private readonly IApplicationDbContext _context;

    public GetTransactionsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<TransactionDto>> Handle(GetTransactionsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Transactions
            .Include(t => t.Category)
            .Where(t => t.UserId == request.UserId);

        var startDate = request.StartDate ?? new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var endDate = request.EndDate ?? startDate.AddMonths(1).AddDays(-1);

        query = query.Where(t => t.TransactionDate >= startDate && t.TransactionDate <= endDate);

        if (request.CategoryId.HasValue)
        {
            query = query.Where(t => t.CategoryId == request.CategoryId.Value);
        }

        if (request.Type.HasValue)
        {
            query = query.Where(t => t.Type == request.Type.Value);
        }

        var transactions = await query
            .OrderByDescending(t => t.TransactionDate)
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

        return transactions;
    }
}
