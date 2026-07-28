using MyBudget.Application.DTOs.Authentication;
using MediatR;

namespace MyBudget.Application.Features.Authentication.Commands.RefreshToken;

public record RefreshTokenCommand(
    string RefreshToken
) : IRequest<AuthenticationResult>;
