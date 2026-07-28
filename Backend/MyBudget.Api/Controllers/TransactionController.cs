using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyBudget.Application.Features.Transactions.Commands.CreateTransaction;
using MyBudget.Application.Features.Transactions.Commands.DeleteTransaction;
using MyBudget.Application.Features.Transactions.Commands.UpdateTransaction;
using MyBudget.Application.Features.Transactions.Queries.GetTransactionById;
using MyBudget.Application.Features.Transactions.Queries.GetTransactions;
using MyBudget.Domain.Enums;
using System.Security.Claims;

namespace MyBudget.Api.Controllers;

/// <summary>
/// Provides endpoints for managing the authenticated user's transactions.
/// </summary>
[Authorize]
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class TransactionController : ControllerBase
{
    private readonly IMediator _mediator;

    public TransactionController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Retrieves a list of transactions for the authenticated user, optionally filtered and sorted.
    /// </summary>
    /// <param name="search">Optional text search on Note, CategoryName or Amount.</param>
    /// <param name="startDate">Optional start date filter.</param>
    /// <param name="endDate">Optional end date filter.</param>
    /// <param name="datePreset">Optional date preset (overrides startDate and endDate).</param>
    /// <param name="categoryId">Optional filter by category ID.</param>
    /// <param name="type">Optional filter by transaction type (Income/Expense/All).</param>
    /// <param name="minAmount">Optional minimum amount filter.</param>
    /// <param name="maxAmount">Optional maximum amount filter.</param>
    /// <param name="sortBy">Optional field to sort by.</param>
    /// <param name="sortDirection">Optional sort direction (Ascending/Descending).</param>
    /// <param name="pageNumber">Optional page number (default 1).</param>
    /// <param name="pageSize">Optional page size (default 20, max 100).</param>
    /// <returns>A paged list of transactions.</returns>
    /// <response code="200">Returns the filtered and paged transactions.</response>
    /// <response code="401">If the user is not authenticated.</response>
    [HttpGet]
    [ProducesResponseType(typeof(MyBudget.Application.Common.Pagination.PagedResult<MyBudget.Application.Features.Transactions.DTOs.TransactionDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? search,
        [FromQuery] DateTime? startDate, 
        [FromQuery] DateTime? endDate, 
        [FromQuery] DatePreset? datePreset,
        [FromQuery] Guid? categoryId, 
        [FromQuery] TransactionType? type,
        [FromQuery] decimal? minAmount,
        [FromQuery] decimal? maxAmount,
        [FromQuery] TransactionSortBy? sortBy,
        [FromQuery] SortDirection? sortDirection,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20)
    {
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdString) || !Guid.TryParse(userIdString, out var userId))
        {
            return Unauthorized();
        }

        var query = new GetTransactionsQuery
        {
            UserId = userId,
            Search = search,
            StartDate = startDate,
            EndDate = endDate,
            DatePreset = datePreset,
            CategoryId = categoryId,
            Type = type,
            MinAmount = minAmount,
            MaxAmount = maxAmount,
            SortBy = sortBy,
            SortDirection = sortDirection,
            PageNumber = pageNumber,
            PageSize = pageSize
        };

        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Retrieves a specific transaction by its ID.
    /// </summary>
    /// <param name="id">The ID of the transaction.</param>
    /// <returns>The transaction details.</returns>
    /// <response code="200">Returns the requested transaction.</response>
    /// <response code="401">If the user is not authenticated.</response>
    /// <response code="404">If the transaction does not exist or does not belong to the user.</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(MyBudget.Application.Features.Transactions.DTOs.TransactionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdString) || !Guid.TryParse(userIdString, out var userId))
        {
            return Unauthorized();
        }

        var query = new GetTransactionByIdQuery
        {
            UserId = userId,
            Id = id
        };

        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Creates a new transaction.
    /// </summary>
    /// <param name="command">The transaction creation command.</param>
    /// <returns>The ID of the newly created transaction.</returns>
    /// <response code="200">Transaction created successfully.</response>
    /// <response code="400">If the request is invalid.</response>
    /// <response code="401">If the user is not authenticated.</response>
    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Create([FromBody] CreateTransactionCommand command)
    {
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdString) || !Guid.TryParse(userIdString, out var userId))
        {
            return Unauthorized();
        }

        command.UserId = userId;
        var transactionId = await _mediator.Send(command);
        
        return Ok(transactionId);
    }

    /// <summary>
    /// Updates an existing transaction.
    /// </summary>
    /// <param name="id">The ID of the transaction to update.</param>
    /// <param name="command">The update command containing the new details.</param>
    /// <returns>No content on success.</returns>
    /// <response code="204">Transaction updated successfully.</response>
    /// <response code="400">If the request is invalid.</response>
    /// <response code="401">If the user is not authenticated.</response>
    /// <response code="404">If the transaction does not exist or does not belong to the user.</response>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTransactionCommand command)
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
    /// Deletes a transaction.
    /// </summary>
    /// <param name="id">The ID of the transaction to delete.</param>
    /// <returns>No content on success.</returns>
    /// <response code="204">Transaction deleted successfully.</response>
    /// <response code="401">If the user is not authenticated.</response>
    /// <response code="404">If the transaction does not exist or does not belong to the user.</response>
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

        var command = new DeleteTransactionCommand
        {
            UserId = userId,
            Id = id
        };

        await _mediator.Send(command);
        return NoContent();
    }
}
