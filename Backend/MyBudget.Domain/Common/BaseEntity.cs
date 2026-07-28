namespace MyBudget.Domain.Common;

public abstract class BaseEntity : IEntity
{
    public Guid Id { get; init; } = Guid.NewGuid();
}
