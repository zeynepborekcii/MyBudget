using FluentValidation;

namespace MyBudget.Application.Features.Profile.Commands.UpdateProfile;

public class UpdateProfileCommandValidator : AbstractValidator<UpdateProfileCommand>
{
    public UpdateProfileCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("UserId is required.");

        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First Name is required.")
            .MinimumLength(2).WithMessage("First Name must be at least 2 characters.")
            .MaximumLength(50).WithMessage("First Name must not exceed 50 characters.");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last Name is required.")
            .MinimumLength(2).WithMessage("Last Name must be at least 2 characters.")
            .MaximumLength(50).WithMessage("Last Name must not exceed 50 characters.");
    }
}
