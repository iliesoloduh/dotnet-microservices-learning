using FluentValidation;

namespace ProjectTracker.Application.Queries.TaskItems
{
    public class GetProjectTasksQueryValidator : AbstractValidator<GetProjectTasksQuery>
    {
        public GetProjectTasksQueryValidator()
        {
            RuleFor(x => x.PageNumber).GreaterThanOrEqualTo(1);
            RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        }
    }
}
