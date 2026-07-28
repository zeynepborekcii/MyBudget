using MyBudget.Application.DTOs.Authentication;
using MediatR;

namespace MyBudget.Application.Features.Authentication.Commands.Register;

public record RegisterCommand(
    string Email,
    string Password,
    string FirstName,
    string LastName
) : IRequest<AuthenticationResult>;
