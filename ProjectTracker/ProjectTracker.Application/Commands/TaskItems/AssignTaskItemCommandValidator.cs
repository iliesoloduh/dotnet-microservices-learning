using FluentValidation;

namespace ProjectTracker.Application.Commands.TaskItems
{
    public class AssignTaskItemCommandValidator : AbstractValidator<AssignTaskItemCommand>
    {
        public AssignTaskItemCommandValidator()
        {
            RuleFor(x => x.UserId).GreaterThan(0).When(x => x.UserId.HasValue);
        }
    }
}
