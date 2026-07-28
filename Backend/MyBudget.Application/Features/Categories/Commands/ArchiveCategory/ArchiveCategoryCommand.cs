using MediatR;
using System.Text.Json.Serialization;

namespace MyBudget.Application.Features.Categories.Commands.ArchiveCategory;

public class ArchiveCategoryCommand : IRequest<Unit>
{
    [JsonIgnore]
    public Guid UserId { get; set; }

    public Guid Id { get; set; }
}
