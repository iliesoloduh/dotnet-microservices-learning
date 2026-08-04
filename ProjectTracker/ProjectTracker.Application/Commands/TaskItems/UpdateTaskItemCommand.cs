using MediatR;
using Microsoft.Extensions.Logging;
using ProjectTracker.Application.Abstractions;
using ProjectTracker.Application.Dtos;
using ProjectTracker.Domain.Common;

namespace ProjectTracker.Application.Commands.TaskItems
{
    public sealed record UpdateTaskItemCommand(int Id, UpdateTaskItemDto Dto) : IRequest<Result>;

    public sealed class UpdateTaskItemCommandHandler(
        ITaskItemRepository taskItemRepository,
        ILogger<UpdateTaskItemCommand> logger)
        : IRequestHandler<UpdateTaskItemCommand, Result>
    {
        public async Task<Result> Handle(UpdateTaskItemCommand request, CancellationToken cancellationToken)
        {
            var task = await taskItemRepository.GetByIdAsync(request.Id, cancellationToken);

            if (task is null)
            {
                logger.LogWarning("Task {TaskId} not found", request.Id);
                return Result.Failure("Task not found.");
            }

            task.Title = request.Dto.Title;
            task.Description = request.Dto.Description;
            task.Priority = request.Dto.Priority;
            task.DueDate = request.Dto.DueDate;

            taskItemRepository.Update(task);
            await taskItemRepository.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Task {TaskId} updated", task.Id);

            return Result.Success();
        }
    }
}
