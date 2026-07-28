using MediatR;
using MyBudget.Application.Features.UserSettings.DTOs;

namespace MyBudget.Application.Features.UserSettings.Queries.GetUserSettings;

public class GetUserSettingsQuery : IRequest<UserSettingsDto>
{
    public Guid UserId { get; set; }
}
