using MediatR;
using Microsoft.Extensions.Logging;
using ProjectTracker.Application.Abstractions;
using ProjectTracker.Application.Common.Models;
using ProjectTracker.Application.Dtos;
using ProjectTracker.Application.Mappings;

namespace ProjectTracker.Application.Queries.Projects
{
    public sealed record GetAllProjectsQuery(int PageNumber, int PageSize) : IRequest<PagedResult<ViewProjectDto>>;

    public sealed class GetAllProjectsQueryHandler(
        IProjectRepository projectRepository, 
        ILogger<GetAllProjectsQuery> logger) 
        : IRequestHandler<GetAllProjectsQuery, PagedResult<ViewProjectDto>>
    {
        public async Task<PagedResult<ViewProjectDto>> Handle(GetAllProjectsQuery request, CancellationToken cancellationToken)
        {
            var (items, totalCount) = await projectRepository.GetAllAsync(
                request.PageNumber,
                request.PageSize,
                cancellationToken);

            logger.LogInformation("Succesfully retrieved {Count} projects", items.Count);

            return new PagedResult<ViewProjectDto>
            {
                Items = [.. items.Select(p => p.ToDto())],
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalCount = totalCount
            };
        }
    }
}
