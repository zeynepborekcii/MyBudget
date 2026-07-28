using FluentValidation;

namespace MyBudget.Application.Features.Transactions.Commands.CreateTransaction;

public class CreateTransactionCommandValidator : AbstractValidator<CreateTransactionCommand>
{
    public CreateTransactionCommandValidator()
    {
        RuleFor(v => v.CategoryId)
            .NotEmpty().WithMessage("Kategori seçimi zorunludur.");

        RuleFor(v => v.Amount)
            .GreaterThan(0).WithMessage("Tutar 0'dan büyük olmalıdır.")
            .LessThan(1_000_000_000).WithMessage("Tutar makul bir sınır içinde olmalıdır.");

        RuleFor(v => v.Type)
            .IsInEnum().WithMessage("Geçersiz işlem tipi.");

        RuleFor(v => v.TransactionDate)
            .NotEmpty().WithMessage("İşlem tarihi zorunludur.")
            .LessThanOrEqualTo(DateTime.UtcNow.AddDays(1)).WithMessage("İşlem tarihi geleceğe dönük olamaz (1 günlük tolerans dâhilinde).");

        RuleFor(v => v.Note)
            .MaximumLength(500).WithMessage("Not alanı en fazla 500 karakter olabilir.");
    }
}
