using MediatR;
using Microsoft.Extensions.Logging;
using ProjectTracker.Application.Abstractions;
using ProjectTracker.Application.Common.Models;
using ProjectTracker.Application.Dtos;
using ProjectTracker.Application.Mappings;

namespace ProjectTracker.Application.Queries.TaskItems
{
    public sealed record GetProjectTasksQuery(int ProjectId, int PageNumber, int PageSize) : IRequest<PagedResult<ViewTaskItemDto>>;

    public sealed class GetProjectTasksQueryHandler(
        ITaskItemRepository taskItemRepository,
        ILogger<GetProjectTasksQuery> logger)
        : IRequestHandler<GetProjectTasksQuery, PagedResult<ViewTaskItemDto>>
    {
        public async Task<PagedResult<ViewTaskItemDto>> Handle(GetProjectTasksQuery request, CancellationToken cancellationToken)
        {
            var (items, totalCount) = await taskItemRepository.GetByProjectIdAsync(
                request.ProjectId,
                request.PageNumber,
                request.PageSize,
                cancellationToken);

            logger.LogInformation("Succesfully retrieved {Count} tasks for project {ProjectId}", items.Count, request.ProjectId);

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
