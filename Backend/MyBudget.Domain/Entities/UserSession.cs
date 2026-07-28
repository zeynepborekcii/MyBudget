using MyBudget.Domain.Common;

namespace MyBudget.Domain.Entities;

public class UserSession : BaseAuditableEntity
{
    public Guid UserId { get; set; }
    
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    
    public string? DeviceName { get; set; }
    public string? IpAddress { get; set; }
    public bool IsRevoked { get; set; }

    public User User { get; set; } = null!;
}
