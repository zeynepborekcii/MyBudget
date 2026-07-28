using FluentValidation;

namespace MyBudget.Application.Features.Categories.Commands.CreateCategory;

public class CreateCategoryCommandValidator : AbstractValidator<CreateCategoryCommand>
{
    public CreateCategoryCommandValidator()
    {
        RuleFor(v => v.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(100).WithMessage("Name must not exceed 100 characters.");

        RuleFor(v => v.Type)
            .IsInEnum().WithMessage("Invalid category type.");

        RuleFor(v => v.IconCode)
            .NotEmpty().WithMessage("IconCode is required.")
            .MaximumLength(50).WithMessage("IconCode must not exceed 50 characters.");

        RuleFor(v => v.ColorHex)
            .NotEmpty().WithMessage("ColorHex is required.")
            .Matches("^#(?:[0-9a-fA-F]{3}){1,2}$").WithMessage("ColorHex must be a valid hex color code.");
    }
}
