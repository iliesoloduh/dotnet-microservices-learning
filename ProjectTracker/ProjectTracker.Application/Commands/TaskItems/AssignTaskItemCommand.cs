using MediatR;
using Microsoft.Extensions.Logging;
using ProjectTracker.Application.Abstractions;
using ProjectTracker.Domain.Common;

namespace ProjectTracker.Application.Commands.TaskItems
{
    public sealed record AssignTaskItemCommand(int TaskId, int? UserId) : IRequest<Result>;

    public sealed class AssignTaskItemCommandHandler(
        ITaskItemRepository taskItemRepository,
        IUserRepository userRepository,
        ILogger<AssignTaskItemCommand> logger)
        : IRequestHandler<AssignTaskItemCommand, Result>
    {
        public async Task<Result> Handle(AssignTaskItemCommand request, CancellationToken cancellationToken)
        {
            var task = await taskItemRepository.GetByIdAsync(request.TaskId, cancellationToken);

            if (task is null)
                return Result.Failure("Task not found.");

            if (request.UserId is int userId)
            {
                var userExists = await userRepository.ExistsAsync(userId, cancellationToken);

                if (!userExists)
                    return Result.Failure("User not found.");
            }

            task.AssigneeId = request.UserId;

            taskItemRepository.Update(task);
            await taskItemRepository.SaveChangesAsync(cancellationToken);

            if (request.UserId.HasValue)
            {
                logger.LogInformation("Task {TaskId} was assigned on user {UserId}", request.TaskId, request.UserId);
            }
            else
            {
                logger.LogInformation("Task {TaskId} was unassigned", request.TaskId);
            }

            return Result.Success();
        }
    }
}
