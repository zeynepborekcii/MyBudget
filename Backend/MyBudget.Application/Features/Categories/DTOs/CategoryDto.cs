using MyBudget.Domain.Enums;

namespace MyBudget.Application.Features.Categories.DTOs;

public class CategoryDto
{
    public Guid Id { get; set; }
    public Guid? UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public TransactionType Type { get; set; }
    public string IconCode { get; set; } = string.Empty;
    public string ColorHex { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
    public bool IsDefault { get; set; }
    public bool IsArchived { get; set; }
}
