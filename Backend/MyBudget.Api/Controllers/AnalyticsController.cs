using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyBudget.Application.Features.Analytics.Queries.GetDashboard;
using System.Security.Claims;

namespace MyBudget.Api.Controllers;

/// <summary>
/// Provides endpoints for retrieving user analytics and dashboard summaries.
/// </summary>
[Authorize]
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AnalyticsController : ControllerBase
{
    private readonly IMediator _mediator;

    public AnalyticsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Retrieves the current month's dashboard summary for the authenticated user.
    /// </summary>
    /// <returns>A summary of income, expenses, balance, and recent transactions.</returns>
    /// <response code="200">Returns the dashboard summary.</response>
    /// <response code="401">If the user is not authenticated.</response>
    [HttpGet("dashboard")]
    [ProducesResponseType(typeof(MyBudget.Application.Features.Analytics.DTOs.DashboardDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetDashboard()
    {
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdString) || !Guid.TryParse(userIdString, out var userId))
        {
            return Unauthorized();
        }

        var query = new GetDashboardQuery
        {
            UserId = userId
        };

        var result = await _mediator.Send(query);
        return Ok(result);
    }
}
