using System.IO;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyBudget.Application.Features.Receipts.Commands.UploadReceipt;
using MyBudget.Application.Features.Receipts.DTOs;
using MyBudget.Application.Features.Receipts.Queries.GetReceiptPreview;

namespace MyBudget.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ReceiptController : ControllerBase
{
    private readonly IMediator _mediator;

    public ReceiptController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("upload")]
    [ProducesResponseType(typeof(UploadReceiptResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest("Dosya boş olamaz.");
        }

        using var stream = file.OpenReadStream();

        var command = new UploadReceiptCommand
        {
            Content = stream,
            Extension = Path.GetExtension(file.FileName),
            ContentType = file.ContentType,
            Length = file.Length
        };

        var response = await _mediator.Send(command);

        return Ok(response);
    }

    [HttpGet("{receiptImageId}")]
    [ProducesResponseType(typeof(FileStreamResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPreview(string receiptImageId)
    {
        if (string.IsNullOrWhiteSpace(receiptImageId))
        {
            return BadRequest();
        }

        var query = new GetReceiptPreviewQuery
        {
            ReceiptImageId = receiptImageId
        };

        var stream = await _mediator.Send(query);

        if (stream == null)
        {
            return NotFound();
        }

        var ext = Path.GetExtension(receiptImageId).ToLower();
        var contentType = ext == ".png" ? "image/png" : "image/jpeg";

        return File(stream, contentType);
    }
}
