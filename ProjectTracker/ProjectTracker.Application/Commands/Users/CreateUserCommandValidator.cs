using FluentValidation;

namespace ProjectTracker.Application.Commands.Users
{
    public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
    {
        public CreateUserCommandValidator()
        {
            RuleFor(x => x.Dto.Name).NotEmpty().MaximumLength(200);
            RuleFor(x => x.Dto.Email).NotEmpty().MaximumLength(255).EmailAddress().WithMessage("Please enter a valid email address.");
        }
    }
}
