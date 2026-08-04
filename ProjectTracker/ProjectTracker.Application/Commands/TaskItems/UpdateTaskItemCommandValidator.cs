using FluentValidation;

namespace ProjectTracker.Application.Commands.TaskItems
{
    public class UpdateTaskItemCommandValidator : AbstractValidator<UpdateTaskItemCommand>
    {
        public UpdateTaskItemCommandValidator()
        {
            RuleFor(x => x.Dto.Title).NotEmpty().MaximumLength(200);
            RuleFor(x => x.Dto.Description).MaximumLength(2000);
            RuleFor(x => x.Dto.Priority).InclusiveBetween(1, 5);
        }
    }
}
