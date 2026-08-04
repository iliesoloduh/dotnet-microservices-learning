using FluentValidation;

namespace ProjectTracker.Application.Commands.TaskItems
{
    public class CreateTaskItemCommandValidator : AbstractValidator<CreateTaskItemCommand>
    {
        public CreateTaskItemCommandValidator()
        {
            RuleFor(x => x.Dto.Title).NotEmpty().MaximumLength(200);
            RuleFor(x => x.Dto.Description).MaximumLength(2000);
            RuleFor(x => x.Dto.Priority).InclusiveBetween(1, 5);
            RuleFor(x => x.Dto.ProjectId).GreaterThan(0);
            RuleFor(x => x.Dto.DueDate).Must(date => date > DateTime.UtcNow).WithMessage("Due date must be in the future.");
        }
    }
}
