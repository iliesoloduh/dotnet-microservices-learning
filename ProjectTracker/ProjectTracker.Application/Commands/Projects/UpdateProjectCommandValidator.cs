using FluentValidation;

namespace ProjectTracker.Application.Commands.Projects
{
    public class UpdateProjectCommandValidator : AbstractValidator<UpdateProjectCommand>
    {
        public UpdateProjectCommandValidator()
        {
            RuleFor(x => x.Dto.Name).NotEmpty().MaximumLength(200);
            RuleFor(x => x.Dto.Description).MaximumLength(1000);
        }
    }
}
