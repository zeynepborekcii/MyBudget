using MediatR;
using Microsoft.EntityFrameworkCore;
using MyBudget.Application.Features.Categories.DTOs;
using MyBudget.Application.Interfaces.Context;

namespace MyBudget.Application.Features.Categories.Queries.GetAllCategories;

public class GetAllCategoriesQueryHandler : IRequestHandler<GetAllCategoriesQuery, List<CategoryDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllCategoriesQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<CategoryDto>> Handle(GetAllCategoriesQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Categories
            .Where(c => c.UserId == null || c.UserId == request.UserId);

        if (!request.IncludeArchived)
        {
            query = query.Where(c => !c.IsArchived);
        }

        if (request.Type.HasValue)
        {
            query = query.Where(c => c.Type == request.Type.Value);
        }

        var categories = await query
            .OrderBy(c => c.DisplayOrder)
            .ThenBy(c => c.Name)
            .Select(c => new CategoryDto
            {
                Id = c.Id,
                UserId = c.UserId,
                Name = c.Name,
                Type = c.Type,
                IconCode = c.IconCode,
                ColorHex = c.ColorHex,
                DisplayOrder = c.DisplayOrder,
                IsDefault = c.IsDefault,
                IsArchived = c.IsArchived
            })
            .ToListAsync(cancellationToken);

        return categories;
    }
}
