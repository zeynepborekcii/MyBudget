using FluentValidation;

namespace MyBudget.Application.Features.Receipts.Commands.UploadReceipt;

public class UploadReceiptCommandValidator : AbstractValidator<UploadReceiptCommand>
{
    public UploadReceiptCommandValidator()
    {
        RuleFor(v => v.Length)
            .GreaterThan(0)
            .WithMessage("Dosya boş olamaz.")
            .LessThanOrEqualTo(5 * 1024 * 1024)
            .WithMessage("Dosya boyutu 5 MB'ı geçemez.");

        RuleFor(v => v.Extension)
            .NotEmpty()
            .Must(ext => ext.ToLower() == ".jpg" || ext.ToLower() == ".jpeg" || ext.ToLower() == ".png")
            .WithMessage("Sadece .jpg, .jpeg ve .png uzantılı dosyalar desteklenmektedir.");

        RuleFor(v => v.ContentType)
            .NotEmpty()
            .Must(ct => ct.ToLower() == "image/jpeg" || ct.ToLower() == "image/png")
            .WithMessage("Sadece image/jpeg ve image/png MIME tipleri desteklenmektedir.");

        RuleFor(v => v)
            .Must(v => 
            {
                var ext = v.Extension.ToLower();
                var ct = v.ContentType.ToLower();

                if ((ext == ".jpg" || ext == ".jpeg") && ct != "image/jpeg") return false;
                if (ext == ".png" && ct != "image/png") return false;

                return true;
            })
            .WithMessage("Dosya uzantısı ile MIME tipi uyuşmuyor.");
    }
}
