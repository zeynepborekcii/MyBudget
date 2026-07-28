using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyBudget.Application.Features.Categories.Queries.GetAllCategories;
using MyBudget.Domain.Enums;
using System.Security.Claims;

namespace MyBudget.Api.Controllers;

/// <summary>
/// Provides endpoints for managing user categories.
/// </summary>
[Authorize]
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class CategoryController : ControllerBase
{
    private readonly IMediator _mediator;

    public CategoryController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Retrieves all categories for the authenticated user.
    /// </summary>
    /// <param name="includeArchived">Whether to include archived categories in the result.</param>
    /// <param name="type">Optional filter by transaction type.</param>
    /// <returns>A list of categories.</returns>
    /// <response code="200">Returns the categories.</response>
    /// <response code="401">If the user is not authenticated.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<MyBudget.Application.Features.Categories.DTOs.CategoryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetAll([FromQuery] bool includeArchived = false, [FromQuery] TransactionType? type = null)
    {
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdString) || !Guid.TryParse(userIdString, out var userId))
        {
            return Unauthorized();
        }

        var query = new GetAllCategoriesQuery
        {
            UserId = userId,
            IncludeArchived = includeArchived,
            Type = type
        };

        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Creates a new category.
    /// </summary>
    /// <param name="command">The category creation command.</param>
    /// <returns>The ID of the newly created category.</returns>
    /// <response code="200">Category created successfully.</response>
    /// <response code="400">If the request is invalid.</response>
    /// <response code="401">If the user is not authenticated.</response>
    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Create([FromBody] MyBudget.Application.Features.Categories.Commands.CreateCategory.CreateCategoryCommand command)
    {
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdString) || !Guid.TryParse(userIdString, out var userId))
        {
            return Unauthorized();
        }

        command.UserId = userId;
        var categoryId = await _mediator.Send(command);
        
        return Ok(categoryId);
    }

    /// <summary>
    /// Updates an existing category.
    /// </summary>
    /// <param name="id">The ID of the category to update.</param>
    /// <param name="command">The update command containing the new details.</param>
    /// <returns>No content on success.</returns>
    /// <response code="204">Category updated successfully.</response>
    /// <response code="400">If the request is invalid.</response>
    /// <response code="401">If the user is not authenticated.</response>
    /// <response code="404">If the category does not exist or does not belong to the user.</response>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] MyBudget.Application.Features.Categories.Commands.UpdateCategory.UpdateCategoryCommand command)
    {
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdString) || !Guid.TryParse(userIdString, out var userId))
        {
            return Unauthorized();
        }

        command.UserId = userId;
        command.Id = id;
        
        await _mediator.Send(command);
        return NoContent();
    }

    /// <summary>
    /// Deletes a category.
    /// </summary>
    /// <param name="id">The ID of the category to delete.</param>
    /// <returns>No content on success.</returns>
    /// <response code="204">Category deleted successfully.</response>
    /// <response code="401">If the user is not authenticated.</response>
    /// <response code="404">If the category does not exist or does not belong to the user.</response>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdString) || !Guid.TryParse(userIdString, out var userId))
        {
            return Unauthorized();
        }

        var command = new MyBudget.Application.Features.Categories.Commands.DeleteCategory.DeleteCategoryCommand
        {
            UserId = userId,
            Id = id
        };

        await _mediator.Send(command);
        return NoContent();
    }

    /// <summary>
    /// Archives a category, preventing its use in new transactions.
    /// </summary>
    /// <param name="id">The ID of the category to archive.</param>
    /// <returns>No content on success.</returns>
    /// <response code="204">Category archived successfully.</response>
    /// <response code="401">If the user is not authenticated.</response>
    /// <response code="404">If the category does not exist or does not belong to the user.</response>
    [HttpPatch("{id}/archive")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Archive(Guid id)
    {
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdString) || !Guid.TryParse(userIdString, out var userId))
        {
            return Unauthorized();
        }

        var command = new MyBudget.Application.Features.Categories.Commands.ArchiveCategory.ArchiveCategoryCommand
        {
            UserId = userId,
            Id = id
        };

        await _mediator.Send(command);
        return NoContent();
    }
}
