using MediatR;
using Microsoft.EntityFrameworkCore;
using MyBudget.Application.DTOs.Authentication;
using MyBudget.Application.Exceptions;
using MyBudget.Application.Interfaces.Authentication;
using MyBudget.Application.Interfaces.Context;
using MyBudget.Application.Interfaces.Services;
using MyBudget.Domain.Entities;

namespace MyBudget.Application.Features.Authentication.Commands.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthenticationResult>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtProvider _jwtProvider;
    private readonly IDateTimeProvider _dateTimeProvider;

    public LoginCommandHandler(
        IApplicationDbContext dbContext,
        IPasswordHasher passwordHasher,
        IJwtProvider jwtProvider,
        IDateTimeProvider dateTimeProvider)
    {
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
        _jwtProvider = jwtProvider;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<AuthenticationResult> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email.ToLowerInvariant();
        
        var user = await _dbContext.Users.SingleOrDefaultAsync(u => u.Email == email && !u.IsDeleted, cancellationToken);
        if (user == null || !_passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedAccessException("E-posta veya şifre hatalı.");
        }

        var accessToken = _jwtProvider.GenerateAccessToken(user);
        var refreshToken = _jwtProvider.GenerateRefreshToken();

        var userSession = new UserSession
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            RefreshToken = refreshToken,
            ExpiresAt = _dateTimeProvider.UtcNow.AddDays(7),
            IpAddress = "Unknown",
            DeviceName = "Unknown",
            IsRevoked = false,
            CreatedAt = _dateTimeProvider.UtcNow,
            IsDeleted = false
        };

        await _dbContext.UserSessions.AddAsync(userSession, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new AuthenticationResult(accessToken, refreshToken, 60);
    }
}
