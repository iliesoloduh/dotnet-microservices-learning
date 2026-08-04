using FluentValidation;

namespace ProjectTracker.Application.Commands.TaskItems
{
    public class UpdateTaskItemStatusCommandValidator : AbstractValidator<UpdateTaskItemStatusCommand>
    {
        public UpdateTaskItemStatusCommandValidator()
        {
            RuleFor(x => x.NewStatus).IsInEnum();
        }
    }
}
