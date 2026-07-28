using MyBudget.Application.DTOs.Authentication;
using MediatR;

namespace MyBudget.Application.Features.Authentication.Commands.Login;

public record LoginCommand(
    string Email,
    string Password
) : IRequest<AuthenticationResult>;
