using MediatR;
using MyBudget.Domain.Enums;
using System.Text.Json.Serialization;

namespace MyBudget.Application.Features.Categories.Commands.UpdateCategory;

public class UpdateCategoryCommand : IRequest<Unit>
{
    [JsonIgnore]
    public Guid UserId { get; set; }

    [JsonIgnore]
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;
    public TransactionType Type { get; set; }
    public string IconCode { get; set; } = string.Empty;
    public string ColorHex { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
}
