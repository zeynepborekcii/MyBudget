using MediatR;

namespace MyBudget.Application.Features.Authentication.Commands.Logout;

public record LogoutCommand(
    Guid UserId
) : IRequest;
