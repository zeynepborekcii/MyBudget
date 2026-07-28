using MediatR;
using Microsoft.EntityFrameworkCore;
using MyBudget.Application.Exceptions;
using MyBudget.Application.Interfaces.Context;

namespace MyBudget.Application.Features.Categories.Commands.UpdateCategory;

public class UpdateCategoryCommandHandler : IRequestHandler<UpdateCategoryCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public UpdateCategoryCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = await _context.Categories
            .FirstOrDefaultAsync(c => c.Id == request.Id && c.UserId == request.UserId, cancellationToken);

        if (category == null)
        {
            throw new NotFoundException("Category not found.");
        }

        if (category.IsDefault)
        {
            throw new BadRequestException("System categories cannot be modified.");
        }

        if (category.IsArchived)
        {
            throw new BadRequestException("Archived categories cannot be modified.");
        }

        category.Name = request.Name;
        category.Type = request.Type;
        category.IconCode = request.IconCode;
        category.ColorHex = request.ColorHex;
        category.DisplayOrder = request.DisplayOrder;

        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
