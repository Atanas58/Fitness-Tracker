using FitnessTracker.Models.Requests;
using FluentValidation;

namespace FitnessTracker.Host.Validators
{
    public class AddMemberRequestValidator : AbstractValidator<AddMemberRequest>
    {
        public AddMemberRequestValidator()
        {
            RuleFor(x => x.FirstName)
                .NotNull()
                .NotEmpty()
                .MaximumLength(50).WithMessage("First name cannot exceed 50 characters.")
                .MinimumLength(2).WithMessage("First name cannot be below 2 characters.")
                .WithMessage("First name is required.");

            RuleFor(x => x.LastName)
                .NotNull()
                .NotEmpty()
                .MaximumLength(50).WithMessage("Last name cannot exceed 50 characters.")
                .MinimumLength(2).WithMessage("Last name cannot be below 2 characters.");

            RuleFor(x => x.Email)
                .NotNull()
                .NotEmpty()
                .EmailAddress()
                .WithMessage("A valid email is required.");

            RuleFor(x => x.Age)
                .InclusiveBetween(14, 100)
                .WithMessage("Age must be between 14 and 100.");
        }
    }
}
