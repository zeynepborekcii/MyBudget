using MediatR;
using Microsoft.EntityFrameworkCore;
using MyBudget.Application.Exceptions;
using MyBudget.Application.Interfaces.Context;
using MyBudget.Domain.Entities;
using MyBudget.Domain.ValueObjects;

namespace MyBudget.Application.Features.Transactions.Commands.CreateTransaction;

public class CreateTransactionCommandHandler : IRequestHandler<CreateTransactionCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public CreateTransactionCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> Handle(CreateTransactionCommand request, CancellationToken cancellationToken)
    {
        var category = await _context.Categories
            .FirstOrDefaultAsync(c => c.Id == request.CategoryId, cancellationToken);

        if (category == null)
        {
            throw new BadRequestException("Seçilen kategori bulunamadı.");
        }

        if (category.UserId != null && category.UserId != request.UserId)
        {
            throw new BadRequestException("Bu kategoriye işlem ekleme yetkiniz yok.");
        }

        if (category.IsArchived || category.IsDeleted)
        {
            throw new BadRequestException("Arşivlenmiş veya silinmiş bir kategoriye işlem eklenemez.");
        }

        if (category.Type != request.Type)
        {
            throw new BadRequestException($"Kategori tipi ({category.Type}) ile işlem tipi ({request.Type}) uyuşmuyor.");
        }

        var userSettings = await _context.UserSettings
            .FirstOrDefaultAsync(u => u.UserId == request.UserId, cancellationToken);

        var currency = userSettings?.BaseCurrency ?? MyBudget.Domain.Enums.Currency.TRY;

        var transaction = new Transaction
        {
            UserId = request.UserId,
            CategoryId = request.CategoryId,
            Amount = new Money(request.Amount, currency),
            Type = request.Type,
            TransactionDate = request.TransactionDate.ToUniversalTime(),
            ReceiptImageId = request.ReceiptImageId,
            Note = request.Note
        };

        _context.Transactions.Add(transaction);
        await _context.SaveChangesAsync(cancellationToken);

        return transaction.Id;
    }
}
