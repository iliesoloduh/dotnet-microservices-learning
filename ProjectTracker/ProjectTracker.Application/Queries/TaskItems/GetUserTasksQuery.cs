using MediatR;
using Microsoft.Extensions.Logging;
using ProjectTracker.Application.Abstractions;
using ProjectTracker.Application.Common.Models;
using ProjectTracker.Application.Dtos;
using ProjectTracker.Application.Mappings;

namespace ProjectTracker.Application.Queries.TaskItems
{
    public sealed record GetUserTasksQuery(int UserId, int PageNumber, int PageSize) : IRequest<PagedResult<ViewTaskItemDto>>;

    public sealed class GetUserTasksQueryHandler(
        ITaskItemRepository taskItemRepository,
        ILogger<GetUserTasksQuery> logger)
        : IRequestHandler<GetUserTasksQuery, PagedResult<ViewTaskItemDto>>
    {
        public async Task<PagedResult<ViewTaskItemDto>> Handle(GetUserTasksQuery request, CancellationToken cancellationToken)
        {
            var (items, totalCount) = await taskItemRepository.GetByAssigneeIdAsync(
                request.UserId,
                request.PageNumber,
                request.PageSize,
                cancellationToken);

            logger.LogInformation("Succesfully retrieved {Count} tasks for user {UserId}", items.Count, request.UserId);

            return new PagedResult<ViewTaskItemDto>
            {
                Items = [.. items.Select(t => t.ToDto())],
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalCount = totalCount
            };
        }
    }
}
