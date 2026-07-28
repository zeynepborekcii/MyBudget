using System.Text.RegularExpressions;
using FluentValidation;

namespace MyBudget.Application.Features.Receipts.Queries.GetReceiptPreview;

public class GetReceiptPreviewQueryValidator : AbstractValidator<GetReceiptPreviewQuery>
{
    public GetReceiptPreviewQueryValidator()
    {
        RuleFor(v => v.ReceiptImageId)
            .NotEmpty()
            .Must(id => Regex.IsMatch(id, @"^[a-fA-F0-9\-]{36}\.(jpg|jpeg|png)$"))
            .WithMessage("Geçersiz dosya adı formatı.");
    }
}
