using MediatR;
using Microsoft.EntityFrameworkCore;
using MyBudget.Application.Exceptions;
using MyBudget.Application.Features.Transactions.DTOs;
using MyBudget.Application.Interfaces.Context;

namespace MyBudget.Application.Features.Transactions.Queries.GetTransactionById;

public class GetTransactionByIdQueryHandler : IRequestHandler<GetTransactionByIdQuery, TransactionDto>
{
    private readonly IApplicationDbContext _context;

    public GetTransactionByIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<TransactionDto> Handle(GetTransactionByIdQuery request, CancellationToken cancellationToken)
    {
        var transaction = await _context.Transactions
            .Include(t => t.Category)
            .Where(t => t.Id == request.Id && t.UserId == request.UserId)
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
            .FirstOrDefaultAsync(cancellationToken);

        if (transaction == null)
        {
            throw new NotFoundException("İşlem bulunamadı.");
        }

        return transaction;
    }
}
