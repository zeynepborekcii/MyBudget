using System.IO;
using MediatR;

namespace MyBudget.Application.Features.Receipts.Queries.GetReceiptPreview;

public class GetReceiptPreviewQuery : IRequest<Stream?>
{
    public string ReceiptImageId { get; set; } = string.Empty;
}
