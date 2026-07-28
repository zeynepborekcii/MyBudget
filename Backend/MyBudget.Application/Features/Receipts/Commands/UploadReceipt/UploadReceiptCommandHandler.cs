using System.Threading;
using System.Threading.Tasks;
using MediatR;
using MyBudget.Application.Features.Receipts.DTOs;
using MyBudget.Application.Interfaces.Services;

namespace MyBudget.Application.Features.Receipts.Commands.UploadReceipt;

public class UploadReceiptCommandHandler : IRequestHandler<UploadReceiptCommand, UploadReceiptResponseDto>
{
    private readonly IFileStorageService _fileStorageService;

    public UploadReceiptCommandHandler(IFileStorageService fileStorageService)
    {
        _fileStorageService = fileStorageService;
    }

    public async Task<UploadReceiptResponseDto> Handle(UploadReceiptCommand request, CancellationToken cancellationToken)
    {
        var fileName = await _fileStorageService.SaveFileAsync(request.Content, request.Extension.ToLower(), cancellationToken);

        return new UploadReceiptResponseDto
        {
            ReceiptImageId = fileName
        };
    }
}
