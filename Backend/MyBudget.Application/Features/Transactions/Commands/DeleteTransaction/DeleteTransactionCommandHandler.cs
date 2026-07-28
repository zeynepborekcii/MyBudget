using MediatR;
using Microsoft.EntityFrameworkCore;
using MyBudget.Application.Exceptions;
using MyBudget.Application.Interfaces.Context;
using MyBudget.Application.Interfaces.Services;

namespace MyBudget.Application.Features.Transactions.Commands.DeleteTransaction;

public class DeleteTransactionCommandHandler : IRequestHandler<DeleteTransactionCommand, Unit>
{
    private readonly IApplicationDbContext _context;
    private readonly IFileStorageService _fileStorageService;

    public DeleteTransactionCommandHandler(IApplicationDbContext context, IFileStorageService fileStorageService)
    {
        _context = context;
        _fileStorageService = fileStorageService;
    }

    public async Task<Unit> Handle(DeleteTransactionCommand request, CancellationToken cancellationToken)
    {
        var transaction = await _context.Transactions
            .FirstOrDefaultAsync(t => t.Id == request.Id && t.UserId == request.UserId, cancellationToken);

        if (transaction == null)
        {
            throw new NotFoundException("İşlem bulunamadı.");
        }

        if (!string.IsNullOrEmpty(transaction.ReceiptImageId))
        {
            try
            {
                await _fileStorageService.DeleteFileAsync(transaction.ReceiptImageId, cancellationToken);
            }
            catch
            {
                // Receipt deletion must never prevent transaction deletion if the file is already missing or locked.
            }
        }

        transaction.IsDeleted = true;
        transaction.DeletedAt = DateTime.UtcNow;
        transaction.DeletedBy = request.UserId;

        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
