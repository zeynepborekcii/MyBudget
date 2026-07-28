using MyBudget.Domain.Enums;

namespace MyBudget.Application.Features.UserSettings.DTOs;

public class UserSettingsDto
{
    public Currency BaseCurrency { get; set; }
    public ThemeMode Theme { get; set; }
    public string Language { get; set; } = string.Empty;
    public bool NotificationEnabled { get; set; }
    public DateTime CreatedAt { get; set; }
}
