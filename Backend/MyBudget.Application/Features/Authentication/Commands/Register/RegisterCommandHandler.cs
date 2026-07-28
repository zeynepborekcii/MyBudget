using MediatR;
using Microsoft.EntityFrameworkCore;
using MyBudget.Application.DTOs.Authentication;
using MyBudget.Application.Exceptions;
using MyBudget.Application.Interfaces.Authentication;
using MyBudget.Application.Interfaces.Context;
using MyBudget.Application.Interfaces.Services;
using MyBudget.Domain.Entities;

namespace MyBudget.Application.Features.Authentication.Commands.Register;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, AuthenticationResult>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtProvider _jwtProvider;
    private readonly IDateTimeProvider _dateTimeProvider;

    public RegisterCommandHandler(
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

    public async Task<AuthenticationResult> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email.ToLowerInvariant();
        
        if (await _dbContext.Users.AnyAsync(u => u.Email == email, cancellationToken))
        {
            var errors = new Dictionary<string, string[]>
            {
                { "Email", new[] { "Bu e-posta adresi zaten kullanımda." } }
            };
            throw new ValidationException(errors);
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = email,
            PasswordHash = _passwordHasher.Hash(request.Password),
            FirstName = request.FirstName,
            LastName = request.LastName,
            CreatedAt = _dateTimeProvider.UtcNow,
            IsDeleted = false
        };

        var userSettings = new MyBudget.Domain.Entities.UserSettings
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            BaseCurrency = MyBudget.Domain.Enums.Currency.TRY,
            Theme = MyBudget.Domain.Enums.ThemeMode.System,
            Language = "tr-TR",
            CreatedAt = _dateTimeProvider.UtcNow,
            IsDeleted = false
        };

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

        await _dbContext.Users.AddAsync(user, cancellationToken);
        await _dbContext.UserSettings.AddAsync(userSettings, cancellationToken);
        await _dbContext.UserSessions.AddAsync(userSession, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new AuthenticationResult(accessToken, refreshToken, 60); // 60 minutes
    }
}
