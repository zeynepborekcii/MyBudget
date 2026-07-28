using MediatR;
using System.Text.Json.Serialization;

namespace MyBudget.Application.Features.Categories.Commands.DeleteCategory;

public class DeleteCategoryCommand : IRequest<Unit>
{
    [JsonIgnore]
    public Guid UserId { get; set; }

    public Guid Id { get; set; }
}
