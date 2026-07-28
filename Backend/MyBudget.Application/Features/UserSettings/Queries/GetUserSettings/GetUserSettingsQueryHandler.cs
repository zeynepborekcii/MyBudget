using MediatR;
using Microsoft.EntityFrameworkCore;
using MyBudget.Application.Exceptions;
using MyBudget.Application.Features.UserSettings.DTOs;
using MyBudget.Application.Interfaces.Context;
using MyBudget.Domain.Enums;

namespace MyBudget.Application.Features.UserSettings.Queries.GetUserSettings;

public class GetUserSettingsQueryHandler : IRequestHandler<GetUserSettingsQuery, UserSettingsDto>
{
    private readonly IApplicationDbContext _context;

    public GetUserSettingsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<UserSettingsDto> Handle(GetUserSettingsQuery request, CancellationToken cancellationToken)
    {
        var settings = await _context.UserSettings
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.UserId == request.UserId, cancellationToken);

        if (settings == null)
        {
            // Return defaults if not created yet
            return new UserSettingsDto
            {
                BaseCurrency = Currency.TRY,
                Theme = ThemeMode.System,
                Language = "tr",
                NotificationEnabled = true,
                CreatedAt = DateTime.UtcNow
            };
        }

        return new UserSettingsDto
        {
            BaseCurrency = settings.BaseCurrency,
            Theme = settings.Theme,
            Language = settings.Language,
            NotificationEnabled = settings.NotificationEnabled,
            CreatedAt = settings.CreatedAt
        };
    }
}
