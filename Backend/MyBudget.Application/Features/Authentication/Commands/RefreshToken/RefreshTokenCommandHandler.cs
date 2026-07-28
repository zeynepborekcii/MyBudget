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
        var existingToken = await _dbContext.RefreshTokens
            .Include(t => t.User)
            .SingleOrDefaultAsync(t => t.Token == request.RefreshToken, cancellationToken);

        if (existingToken == null || existingToken.User == null || existingToken.User.IsDeleted)
        {
            throw new UnauthorizedAccessException("Geçersiz Refresh Token.");
        }

        if (existingToken.IsRevoked)
        {
            // Security measure: if a revoked token is used, it might be compromised. We could revoke all tokens for this user.
            throw new UnauthorizedAccessException("Refresh Token iptal edilmiş.");
        }

        if (existingToken.IsExpired)
        {
            throw new UnauthorizedAccessException("Refresh Token süresi dolmuş.");
        }

        var accessToken = _jwtProvider.GenerateAccessToken(existingToken.User);
        var newRefreshTokenString = _jwtProvider.GenerateRefreshToken();

        // Revoke the old token
        existingToken.RevokedAt = _dateTimeProvider.UtcNow;
        existingToken.ReplacedByToken = newRefreshTokenString;

        // Create the new token
        var newRefreshToken = new MyBudget.Domain.Entities.RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = existingToken.UserId,
            Token = newRefreshTokenString,
            ExpiresAt = _dateTimeProvider.UtcNow.AddDays(180),
            CreatedAt = _dateTimeProvider.UtcNow
        };

        await _dbContext.RefreshTokens.AddAsync(newRefreshToken, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new AuthenticationResult(accessToken, newRefreshTokenString, 60);
    }
}
