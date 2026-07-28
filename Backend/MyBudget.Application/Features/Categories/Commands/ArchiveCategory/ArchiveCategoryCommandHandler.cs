using MediatR;
using Microsoft.EntityFrameworkCore;
using MyBudget.Application.Exceptions;
using MyBudget.Application.Interfaces.Context;

namespace MyBudget.Application.Features.Categories.Commands.ArchiveCategory;

public class ArchiveCategoryCommandHandler : IRequestHandler<ArchiveCategoryCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public ArchiveCategoryCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(ArchiveCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = await _context.Categories
            .FirstOrDefaultAsync(c => c.Id == request.Id && c.UserId == request.UserId, cancellationToken);

        if (category == null)
        {
            throw new NotFoundException("Category not found.");
        }

        if (category.IsDefault)
        {
            throw new BadRequestException("System categories cannot be archived.");
        }

        category.IsArchived = true;
        
        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
