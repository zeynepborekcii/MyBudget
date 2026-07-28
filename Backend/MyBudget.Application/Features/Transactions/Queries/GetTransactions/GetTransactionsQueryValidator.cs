using FluentValidation;

namespace MyBudget.Application.Features.Transactions.Queries.GetTransactions;

public class GetTransactionsQueryValidator : AbstractValidator<GetTransactionsQuery>
{
    public GetTransactionsQueryValidator()
    {
        RuleFor(v => v.StartDate)
            .LessThanOrEqualTo(DateTime.UtcNow)
            .When(v => v.StartDate.HasValue)
            .WithMessage("Başlangıç tarihi gelecekte olamaz.");

        RuleFor(v => v.EndDate)
            .GreaterThanOrEqualTo(v => v.StartDate)
            .When(v => v.StartDate.HasValue && v.EndDate.HasValue)
            .WithMessage("Bitiş tarihi, başlangıç tarihinden küçük olamaz.")
            .LessThanOrEqualTo(DateTime.UtcNow)
            .When(v => v.EndDate.HasValue)
            .WithMessage("Bitiş tarihi gelecekte olamaz.");

        RuleFor(v => v.MinAmount)
            .GreaterThanOrEqualTo(0)
            .When(v => v.MinAmount.HasValue);

        RuleFor(v => v.MaxAmount)
            .GreaterThanOrEqualTo(0)
            .When(v => v.MaxAmount.HasValue)
            .GreaterThanOrEqualTo(v => v.MinAmount.GetValueOrDefault())
            .When(v => v.MinAmount.HasValue && v.MaxAmount.HasValue)
            .WithMessage("Maksimum tutar, minimum tutardan küçük olamaz.");

        RuleFor(v => v.Type)
            .IsInEnum()
            .When(v => v.Type.HasValue);

        RuleFor(v => v.DatePreset)
            .IsInEnum()
            .When(v => v.DatePreset.HasValue);

        RuleFor(v => v.SortBy)
            .IsInEnum()
            .When(v => v.SortBy.HasValue);

        RuleFor(v => v.SortDirection)
            .IsInEnum()
            .When(v => v.SortDirection.HasValue);

        RuleFor(v => v.PageNumber)
            .GreaterThanOrEqualTo(1)
            .WithMessage("Sayfa numarası 1 veya daha büyük olmalıdır.");

        RuleFor(v => v.PageSize)
            .GreaterThanOrEqualTo(1)
            .WithMessage("Sayfa boyutu 1 veya daha büyük olmalıdır.")
            .LessThanOrEqualTo(100)
            .WithMessage("Sayfa boyutu 100'den büyük olamaz.");
    }
}
