using FluentValidation;

namespace MyBudget.Application.Features.UserSettings.Commands.UpdateUserSettings;

public class UpdateUserSettingsCommandValidator : AbstractValidator<UpdateUserSettingsCommand>
{
    public UpdateUserSettingsCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("UserId is required.");

        RuleFor(x => x.BaseCurrency)
            .IsInEnum().WithMessage("Invalid BaseCurrency.");

        RuleFor(x => x.Theme)
            .IsInEnum().WithMessage("Invalid Theme.");

        RuleFor(x => x.Language)
            .NotEmpty().WithMessage("Language is required.")
            .Must(lang => lang == "tr" || lang == "en").WithMessage("Language must be 'tr' or 'en'.");
    }
}
