using MediatR;
using Microsoft.Extensions.Logging;
using ProjectTracker.Application.Abstractions;
using ProjectTracker.Domain.Common;

namespace ProjectTracker.Application.Commands.TaskItems
{
    public sealed record DeleteTaskItemCommand(int Id) : IRequest<Result>;
    public sealed class DeleteTaskItemCommandHandler(
        ITaskItemRepository taskItemRepository,
        ILogger<DeleteTaskItemCommand> logger)
        : IRequestHandler<DeleteTaskItemCommand, Result>
    {
        public async Task<Result> Handle(DeleteTaskItemCommand request, CancellationToken cancellationToken)
        {
            var task = await taskItemRepository.GetByIdAsync(request.Id, cancellationToken);

            if (task is null)
            {
                logger.LogWarning("Task {TaskId} not found", request.Id);
                return Result.Failure("Task not found.");
            }

            taskItemRepository.Delete(task);
            await taskItemRepository.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Task {TaskId} deleted", request.Id);

            return Result.Success();
        }
    }
}
