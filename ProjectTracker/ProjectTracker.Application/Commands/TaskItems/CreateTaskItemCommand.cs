using MediatR;
using Microsoft.Extensions.Logging;
using ProjectTracker.Application.Abstractions;
using ProjectTracker.Application.Dtos;
using ProjectTracker.Application.Mappings;
using ProjectTracker.Domain.Common;

namespace ProjectTracker.Application.Commands.TaskItems
{
    public sealed record CreateTaskItemCommand(CreateTaskItemDto Dto) : IRequest<Result<ViewTaskItemDto>>;

    public sealed class CreateTaskItemCommandHandler(
        ITaskItemRepository taskItemRepository,
        IProjectRepository projectRepository,
        IUserRepository userRepository,
        ILogger<CreateTaskItemCommand> logger)
        : IRequestHandler<CreateTaskItemCommand, Result<ViewTaskItemDto>>
    {
        public async Task<Result<ViewTaskItemDto>> Handle(CreateTaskItemCommand request, CancellationToken cancellationToken)
        {
            var projectExists = await projectRepository.ExistsAsync(request.Dto.ProjectId, cancellationToken);

            if (!projectExists)
                return Result<ViewTaskItemDto>.Failure("Project not found.");

            if (request.Dto.AssigneeId is int assigneeId)
            {
                var userExists = await userRepository.ExistsAsync(assigneeId, cancellationToken);

                if (!userExists)
                    return Result<ViewTaskItemDto>.Failure("Assignee not found.");
            }

            var task = request.Dto.ToEntity();

            await taskItemRepository.AddAsync(task, cancellationToken);
            await taskItemRepository.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Task {TaskId} created for project {ProjectId}", task.Id, task.ProjectId);

            return Result<ViewTaskItemDto>.Success(task.ToDto());
        }
    }
}
