using MediatR;
using Microsoft.EntityFrameworkCore;
using MyBudget.Application.Exceptions;
using MyBudget.Application.Interfaces.Context;
using MyBudget.Domain.ValueObjects;
using MyBudget.Application.Interfaces.Services;

namespace MyBudget.Application.Features.Transactions.Commands.UpdateTransaction;

public class UpdateTransactionCommandHandler : IRequestHandler<UpdateTransactionCommand, Unit>
{
    private readonly IApplicationDbContext _context;
    private readonly IFileStorageService _fileStorageService;

    public UpdateTransactionCommandHandler(IApplicationDbContext context, IFileStorageService fileStorageService)
    {
        _context = context;
        _fileStorageService = fileStorageService;
    }

    public async Task<Unit> Handle(UpdateTransactionCommand request, CancellationToken cancellationToken)
    {
        var transaction = await _context.Transactions
            .FirstOrDefaultAsync(t => t.Id == request.Id && t.UserId == request.UserId, cancellationToken);

        if (transaction == null)
        {
            throw new NotFoundException("İşlem bulunamadı.");
        }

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

        // Maintain the currency it was originally created with, or update to current settings?
        // Usually, editing amount doesn't change currency unless specified. Since DTO has no currency, 
        // we keep the existing currency.
        var currentCurrency = transaction.Amount.Currency;

        if (transaction.ReceiptImageId != request.ReceiptImageId)
        {
            if (!string.IsNullOrEmpty(transaction.ReceiptImageId))
            {
                try
                {
                    await _fileStorageService.DeleteFileAsync(transaction.ReceiptImageId, cancellationToken);
                }
                catch
                {
                    // Receipt deletion must never prevent transaction update/deletion if the file is already missing or locked.
                }
            }
        }

        transaction.CategoryId = request.CategoryId;
        transaction.Amount = new Money(request.Amount, currentCurrency);
        transaction.Type = request.Type;
        transaction.TransactionDate = request.TransactionDate.ToUniversalTime();
        transaction.ReceiptImageId = request.ReceiptImageId;
        transaction.Note = request.Note;

        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
