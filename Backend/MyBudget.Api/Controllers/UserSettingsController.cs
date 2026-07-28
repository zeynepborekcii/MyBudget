using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyBudget.Application.Features.UserSettings.Commands.UpdateUserSettings;
using MyBudget.Application.Features.UserSettings.Queries.GetUserSettings;
using System.Security.Claims;

namespace MyBudget.Api.Controllers;

/// <summary>
/// Provides endpoints for managing the authenticated user's settings.
/// </summary>
[Authorize]
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class UserSettingsController : ControllerBase
{
    private readonly IMediator _mediator;

    public UserSettingsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Retrieves the settings of the authenticated user.
    /// </summary>
    /// <returns>The user's settings details.</returns>
    /// <response code="200">Returns the user's settings.</response>
    /// <response code="401">If the user is not authenticated.</response>
    [HttpGet]
    [ProducesResponseType(typeof(MyBudget.Application.Features.UserSettings.DTOs.UserSettingsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetUserSettings()
    {
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdString) || !Guid.TryParse(userIdString, out var userId))
        {
            return Unauthorized();
        }

        var query = new GetUserSettingsQuery { UserId = userId };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Updates the settings of the authenticated user.
    /// </summary>
    /// <param name="command">The update command containing the new settings.</param>
    /// <returns>No content on success.</returns>
    /// <response code="204">Settings updated successfully.</response>
    /// <response code="400">If the request is invalid.</response>
    /// <response code="401">If the user is not authenticated.</response>
    [HttpPut]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UpdateUserSettings([FromBody] UpdateUserSettingsCommand command)
    {
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdString) || !Guid.TryParse(userIdString, out var userId))
        {
            return Unauthorized();
        }

        command.UserId = userId; // Ownership assignment
        await _mediator.Send(command);
        return NoContent();
    }
}
