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
        var activeTokens = await _dbContext.RefreshTokens
            .Where(t => t.UserId == request.UserId && t.RevokedAt == null && t.ExpiresAt > _dateTimeProvider.UtcNow)
            .ToListAsync(cancellationToken);

        if (activeTokens.Any())
        {
            foreach (var token in activeTokens)
            {
                token.RevokedAt = _dateTimeProvider.UtcNow;
            }
            
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
