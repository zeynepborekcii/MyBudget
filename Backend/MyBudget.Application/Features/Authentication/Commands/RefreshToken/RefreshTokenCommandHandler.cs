using MediatR;
using Microsoft.EntityFrameworkCore;
using MyBudget.Application.DTOs.Authentication;
using MyBudget.Application.Interfaces.Authentication;
using MyBudget.Application.Interfaces.Context;
using MyBudget.Application.Interfaces.Services;
using MyBudget.Domain.Entities;

namespace MyBudget.Application.Features.Authentication.Commands.RefreshToken;

public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, AuthenticationResult>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IJwtProvider _jwtProvider;
    private readonly IDateTimeProvider _dateTimeProvider;

    public RefreshTokenCommandHandler(
        IApplicationDbContext dbContext,
        IJwtProvider jwtProvider,
        IDateTimeProvider dateTimeProvider)
    {
        _dbContext = dbContext;
        _jwtProvider = jwtProvider;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<AuthenticationResult> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var session = await _dbContext.UserSessions
            .Include(s => s.User)
            .SingleOrDefaultAsync(s => s.RefreshToken == request.RefreshToken && !s.IsRevoked && !s.IsDeleted, cancellationToken);

        if (session == null || session.User == null || session.User.IsDeleted)
        {
            throw new UnauthorizedAccessException("Geçersiz Refresh Token.");
        }

        if (session.ExpiresAt <= _dateTimeProvider.UtcNow)
        {
            session.IsRevoked = true;
            session.UpdatedAt = _dateTimeProvider.UtcNow;
            await _dbContext.SaveChangesAsync(cancellationToken);
            throw new UnauthorizedAccessException("Refresh Token süresi dolmuş.");
        }

        var accessToken = _jwtProvider.GenerateAccessToken(session.User);
        var newRefreshToken = _jwtProvider.GenerateRefreshToken();

        session.RefreshToken = newRefreshToken;
        session.ExpiresAt = _dateTimeProvider.UtcNow.AddDays(7);
        session.UpdatedAt = _dateTimeProvider.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new AuthenticationResult(accessToken, newRefreshToken, 60);
    }
}
