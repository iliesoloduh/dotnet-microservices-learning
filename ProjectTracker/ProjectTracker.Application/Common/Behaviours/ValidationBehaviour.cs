using FluentValidation;
using MediatR;

namespace ProjectTracker.Application.Common.Behaviours
{
    public class ValidationBehaviour<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
        : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse>
    {
        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            if (!validators.Any())
                return await next(cancellationToken);

            var context = new ValidationContext<TRequest>(request);
            var failures = validators
                .Select(x => x.Validate(context))
                .SelectMany(r => r.Errors)
                .ToList();

            // To avoid AsyncValidatorInvokedSynchronouslyException at runtime when calling the sync Validate()
            // on a validator containing async rules use the snippet below instead of the above LINQ Select/SelectMany
            // foreach (var validator in validators)
            // {
            //     var result = await validator.ValidateAsync(context, cancellationToken);
            //     failures.AddRange(result.Errors);
            // }

            if (failures.Count != 0)
                throw new ValidationException(failures);

            return await next(cancellationToken);
        }
    }
}
