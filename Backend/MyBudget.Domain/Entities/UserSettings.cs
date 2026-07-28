using MyBudget.Domain.Common;
using MyBudget.Domain.Enums;

namespace MyBudget.Domain.Entities;

/// <summary>
/// Kullanıcının sistem üzerindeki kişisel tercihlerini (Theme, Language, BaseCurrency) tutar.
/// </summary>
public class UserSettings : BaseAuditableEntity
{
    public Guid UserId { get; set; }
    
    public Currency BaseCurrency { get; set; } = Currency.TRY;
    public ThemeMode Theme { get; set; } = ThemeMode.System;
    public string Language { get; set; } = "tr";
    public bool NotificationEnabled { get; set; } = true;

    public User User { get; set; } = null!;
}
