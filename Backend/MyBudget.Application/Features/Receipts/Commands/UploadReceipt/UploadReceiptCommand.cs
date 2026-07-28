using System.IO;
using MediatR;
using MyBudget.Application.Features.Receipts.DTOs;

namespace MyBudget.Application.Features.Receipts.Commands.UploadReceipt;

public class UploadReceiptCommand : IRequest<UploadReceiptResponseDto>
{
    public Stream Content { get; set; } = Stream.Null;
    public string Extension { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long Length { get; set; }
}
