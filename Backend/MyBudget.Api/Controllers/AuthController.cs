using MediatR;
using Microsoft.AspNetCore.Mvc;
using MyBudget.Application.Features.Authentication.Commands.Login;
using MyBudget.Application.Features.Authentication.Commands.Logout;
using MyBudget.Application.Features.Authentication.Commands.RefreshToken;
using MyBudget.Application.Features.Authentication.Commands.Register;
using System.Security.Claims;

namespace MyBudget.Api.Controllers;

/// <summary>
/// Provides endpoints for user authentication, registration, and token management.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Registers a new user.
    /// </summary>
    /// <param name="command">The registration details.</param>
    /// <returns>Authentication result including access and refresh tokens.</returns>
    /// <response code="200">User registered successfully.</response>
    /// <response code="400">If the registration details are invalid.</response>
    [HttpPost("register")]
    [ProducesResponseType(typeof(MyBudget.Application.DTOs.Authentication.AuthenticationResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register([FromBody] RegisterCommand command)
    {
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    /// <summary>
    /// Authenticates a user and returns a token.
    /// </summary>
    /// <param name="command">The login credentials.</param>
    /// <returns>Authentication result including access and refresh tokens.</returns>
    /// <response code="200">User authenticated successfully.</response>
    /// <response code="400">If the credentials are invalid.</response>
    [HttpPost("login")]
    [ProducesResponseType(typeof(MyBudget.Application.DTOs.Authentication.AuthenticationResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Login([FromBody] LoginCommand command)
    {
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    /// <summary>
    /// Refreshes an expired access token using a refresh token.
    /// </summary>
    /// <param name="command">The refresh token command containing tokens.</param>
    /// <returns>A new set of access and refresh tokens.</returns>
    /// <response code="200">Tokens refreshed successfully.</response>
    /// <response code="400">If the provided refresh token is invalid or expired.</response>
    [HttpPost("refresh")]
    [ProducesResponseType(typeof(MyBudget.Application.DTOs.Authentication.AuthenticationResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenCommand command)
    {
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    /// <summary>
    /// Logs out a user and invalidates all their refresh tokens.
    /// </summary>
    /// <returns>No content on success.</returns>
    /// <response code="204">Logged out successfully.</response>
    /// <response code="401">If the user is not authenticated.</response>
    [HttpPost("logout")]
    [Microsoft.AspNetCore.Authorization.Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Logout()
    {
        var userIdString = User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdString) || !Guid.TryParse(userIdString, out var userId))
        {
            return Unauthorized();
        }

        var command = new LogoutCommand(userId);
        await _mediator.Send(command);
        return NoContent();
    }
}
