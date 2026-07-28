using MediatR;
using MyBudget.Application.Features.Categories.DTOs;
using MyBudget.Domain.Enums;

namespace MyBudget.Application.Features.Categories.Queries.GetAllCategories;

public class GetAllCategoriesQuery : IRequest<List<CategoryDto>>
{
    public Guid UserId { get; set; }
    public bool IncludeArchived { get; set; }
    public TransactionType? Type { get; set; }
}
