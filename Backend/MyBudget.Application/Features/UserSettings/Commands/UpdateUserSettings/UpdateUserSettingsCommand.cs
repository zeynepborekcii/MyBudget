using MediatR;
using MyBudget.Domain.Enums;

namespace MyBudget.Application.Features.UserSettings.Commands.UpdateUserSettings;

public class UpdateUserSettingsCommand : IRequest<Unit>
{
    [System.Text.Json.Serialization.JsonIgnore]
    public Guid UserId { get; set; }
    public Currency BaseCurrency { get; set; }
    public ThemeMode Theme { get; set; }
    public string Language { get; set; } = string.Empty;
    public bool NotificationEnabled { get; set; }
}
