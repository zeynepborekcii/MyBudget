using MediatR;
using Microsoft.EntityFrameworkCore;
using MyBudget.Application.Interfaces.Context;
using MyBudget.Application.Interfaces.Services;

namespace MyBudget.Application.Features.Authentication.Commands.Logout;

public class LogoutCommandHandler : IRequestHandler<LogoutCommand>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IDateTimeProvider _dateTimeProvider;

    public LogoutCommandHandler(IApplicationDbContext dbContext, IDateTimeProvider dateTimeProvider)
    {
        _dbContext = dbContext;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        var session = await _dbContext.UserSessions
            .SingleOrDefaultAsync(s => s.RefreshToken == request.RefreshToken && !s.IsRevoked && !s.IsDeleted, cancellationToken);

        if (session != null)
        {
            session.IsRevoked = true;
            session.UpdatedAt = _dateTimeProvider.UtcNow;
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
