using agentCS.Application.DTOs;
using FluentValidation;

namespace agentCS.Application.Validators
{
    public class CreateMenuItemRequestValidator : AbstractValidator<CreateMenuItemRequest>
    {
        public CreateMenuItemRequestValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Menu item name is required")
                .MaximumLength(255).WithMessage("Menu item name must not exceed 255 characters");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Description is required")
                .MaximumLength(1000).WithMessage("Description must not exceed 1000 characters");

            RuleFor(x => x.Category)
                .IsInEnum().WithMessage("Category must be a valid category");

            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("Price must be greater than 0");
        }
    }

    public class UpdateMenuItemRequestValidator : AbstractValidator<UpdateMenuItemRequest>
    {
        public UpdateMenuItemRequestValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Menu item name is required")
                .MaximumLength(255).WithMessage("Menu item name must not exceed 255 characters");

            RuleFor(x => x.Description)
                .MaximumLength(1000).WithMessage("Description must not exceed 1000 characters");

            RuleFor(x => x.Category)
                .IsInEnum().WithMessage("Category must be a valid category");

            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("Price must be greater than 0");
        }
    }
}
