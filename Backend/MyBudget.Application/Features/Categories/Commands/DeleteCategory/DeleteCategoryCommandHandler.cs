using MediatR;
using Microsoft.EntityFrameworkCore;
using MyBudget.Application.Exceptions;
using MyBudget.Application.Interfaces.Context;

namespace MyBudget.Application.Features.Categories.Commands.DeleteCategory;

public class DeleteCategoryCommandHandler : IRequestHandler<DeleteCategoryCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public DeleteCategoryCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = await _context.Categories
            .FirstOrDefaultAsync(c => c.Id == request.Id && c.UserId == request.UserId, cancellationToken);

        if (category == null)
        {
            throw new NotFoundException("Category not found.");
        }

        if (category.IsDefault)
        {
            throw new BadRequestException("System categories cannot be deleted or archived.");
        }

        bool hasTransactions = await _context.Transactions
            .AnyAsync(t => t.CategoryId == request.Id, cancellationToken);

        if (hasTransactions)
        {
            throw new BadRequestException("Bu kategoriye bağlı işlemler bulunmaktadır. Lütfen silmek yerine kategoriyi arşivleyiniz.");
        }

        category.IsDeleted = true;
        category.DeletedAt = DateTime.UtcNow;
        category.DeletedBy = request.UserId;
        
        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
