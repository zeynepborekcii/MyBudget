using System.IO;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using MyBudget.Application.Interfaces.Services;

namespace MyBudget.Application.Features.Receipts.Queries.GetReceiptPreview;

public class GetReceiptPreviewQueryHandler : IRequestHandler<GetReceiptPreviewQuery, Stream?>
{
    private readonly IFileStorageService _fileStorageService;

    public GetReceiptPreviewQueryHandler(IFileStorageService fileStorageService)
    {
        _fileStorageService = fileStorageService;
    }

    public async Task<Stream?> Handle(GetReceiptPreviewQuery request, CancellationToken cancellationToken)
    {
        return await _fileStorageService.GetFileStreamAsync(request.ReceiptImageId, cancellationToken);
    }
}
