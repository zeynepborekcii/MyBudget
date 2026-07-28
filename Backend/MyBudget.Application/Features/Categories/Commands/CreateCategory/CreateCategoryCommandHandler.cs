using MediatR;
using Microsoft.EntityFrameworkCore;
using MyBudget.Application.Exceptions;
using MyBudget.Application.Interfaces.Context;
using MyBudget.Domain.Entities;

namespace MyBudget.Application.Features.Categories.Commands.CreateCategory;

public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public CreateCategoryCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
    {
        bool categoryExists = await _context.Categories
            .AnyAsync(c => c.UserId == request.UserId 
                        && c.Type == request.Type 
                        && c.Name.ToLower() == request.Name.ToLower(), cancellationToken);

        if (categoryExists)
        {
            throw new BadRequestException("Bu isimde ve tipte bir kategori zaten mevcut.");
        }

        var category = new Category
        {
            UserId = request.UserId,
            Name = request.Name,
            Type = request.Type,
            IconCode = request.IconCode,
            ColorHex = request.ColorHex,
            DisplayOrder = request.DisplayOrder,
            IsDefault = false, // Users cannot create system categories
            IsArchived = false
        };

        _context.Categories.Add(category);
        await _context.SaveChangesAsync(cancellationToken);

        return category.Id;
    }
}
