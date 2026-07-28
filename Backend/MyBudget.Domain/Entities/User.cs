using MyBudget.Domain.Common;

namespace MyBudget.Domain.Entities;

public class User : BaseAuditableEntity
{
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? ProfileImageId { get; set; }

    public DateTime? LastLoginAt { get; set; }
    public bool IsActive { get; set; } = true;
    public string? SecurityStamp { get; set; }

    public UserSettings? Settings { get; set; }
    
    public ICollection<UserSession> Sessions { get; private set; } = new List<UserSession>();
    public ICollection<Category> Categories { get; private set; } = new List<Category>();
    public ICollection<Transaction> Transactions { get; private set; } = new List<Transaction>();
    public ICollection<ScheduledTransaction> ScheduledTransactions { get; private set; } = new List<ScheduledTransaction>();
    public ICollection<Notification> Notifications { get; private set; } = new List<Notification>();
}
