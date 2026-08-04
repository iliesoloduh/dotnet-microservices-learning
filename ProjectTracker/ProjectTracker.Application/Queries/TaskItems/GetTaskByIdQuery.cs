using MediatR;
using Microsoft.Extensions.Logging;
using ProjectTracker.Application.Abstractions;
using ProjectTracker.Application.Dtos;
using ProjectTracker.Application.Mappings;
using ProjectTracker.Domain.Common;

namespace ProjectTracker.Application.Queries.TaskItems
{
    public sealed record GetTaskByIdQuery(int Id) : IRequest<Result<ViewTaskItemDto>>;

    public sealed class GetTaskByIdQueryHandler(
        ITaskItemRepository taskItemRepository,
        ILogger<GetTaskByIdQuery> logger)
        : IRequestHandler<GetTaskByIdQuery, Result<ViewTaskItemDto>>
    {
        public async Task<Result<ViewTaskItemDto>> Handle(GetTaskByIdQuery request, CancellationToken cancellationToken)
        {
            var task = await taskItemRepository.GetByIdAsync(request.Id, cancellationToken);

            if (task is null)
            {
                logger.LogWarning("Task {TaskId} not found", request.Id);
                return Result<ViewTaskItemDto>.Failure("Task not found.");
            }

            logger.LogInformation("Succesfully retrieved task {TaskId}", request.Id);

            return Result<ViewTaskItemDto>.Success(task.ToDto());
        }
    }
}
