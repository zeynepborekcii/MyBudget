using MediatR;
using Microsoft.EntityFrameworkCore;
using MyBudget.Application.Interfaces.Context;
using DomainSettings = MyBudget.Domain.Entities.UserSettings;

namespace MyBudget.Application.Features.UserSettings.Commands.UpdateUserSettings;

public class UpdateUserSettingsCommandHandler : IRequestHandler<UpdateUserSettingsCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public UpdateUserSettingsCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(UpdateUserSettingsCommand request, CancellationToken cancellationToken)
    {
        var settings = await _context.UserSettings
            .FirstOrDefaultAsync(x => x.UserId == request.UserId, cancellationToken);

        if (settings == null)
        {
            settings = new DomainSettings
            {
                UserId = request.UserId,
                BaseCurrency = request.BaseCurrency,
                Theme = request.Theme,
                Language = request.Language,
                NotificationEnabled = request.NotificationEnabled
            };
            _context.UserSettings.Add(settings);
        }
        else
        {
            settings.BaseCurrency = request.BaseCurrency;
            settings.Theme = request.Theme;
            settings.Language = request.Language;
            settings.NotificationEnabled = request.NotificationEnabled;
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
