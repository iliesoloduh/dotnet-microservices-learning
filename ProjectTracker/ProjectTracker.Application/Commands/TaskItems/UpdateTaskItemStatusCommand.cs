using MediatR;
using Microsoft.Extensions.Logging;
using ProjectTracker.Application.Abstractions;
using ProjectTracker.Domain.Common;
using ProjectTracker.Domain.Enums;

namespace ProjectTracker.Application.Commands.TaskItems
{
    public sealed record UpdateTaskItemStatusCommand(int Id, TaskItemStatus NewStatus) : IRequest<Result>;

    public sealed class UpdateTaskItemStatusCommandHandler(
        ITaskItemRepository taskItemRepository,
        ILogger<UpdateTaskItemStatusCommand> logger)
        : IRequestHandler<UpdateTaskItemStatusCommand, Result>
    {
        public async Task<Result> Handle(UpdateTaskItemStatusCommand request, CancellationToken cancellationToken)
        {
            var task = await taskItemRepository.GetByIdAsync(request.Id, cancellationToken);

            if (task is null)
                return Result.Failure("Task not found.");

            var result = task.ChangeStatus(request.NewStatus);
            if (result.IsFailure)
                return result;

            taskItemRepository.Update(task);
            await taskItemRepository.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Updated status for task {TaskId} to {Status}", task.Id, task.Status);

            return Result.Success();
        }
    }
}
