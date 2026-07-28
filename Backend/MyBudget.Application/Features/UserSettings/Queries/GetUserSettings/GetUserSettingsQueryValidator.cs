using FluentValidation;

namespace MyBudget.Application.Features.UserSettings.Queries.GetUserSettings;

public class GetUserSettingsQueryValidator : AbstractValidator<GetUserSettingsQuery>
{
    public GetUserSettingsQueryValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("UserId is required.");
    }
}
