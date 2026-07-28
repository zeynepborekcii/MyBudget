using MyBudget.Domain.Common;
using MyBudget.Domain.Enums;
using MyBudget.Domain.ValueObjects;

namespace MyBudget.Domain.Entities;

public class ScheduledTransaction : BaseAuditableEntity
{
    public Guid UserId { get; set; }
    public Guid CategoryId { get; set; }
    
    public Money Amount { get; set; } = null!;
    public TransactionType Type { get; set; }
    
    public ScheduleType ScheduleType { get; set; }
    public string? CustomCronExpression { get; set; }
    
    // Scheduler her gün çalışsa bile, yüzbinlerce kayıt arasından BUGÜN çalışacakları 
    // hızlıca (index ile) bulabilmesi için bu alan kritik bir zorunluluktur.
    public DateTime NextExecutionDate { get; set; }

    public User User { get; set; } = null!;
    public Category Category { get; set; } = null!;
}
