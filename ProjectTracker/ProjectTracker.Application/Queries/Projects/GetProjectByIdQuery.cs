using MediatR;
using Microsoft.Extensions.Logging;
using ProjectTracker.Application.Abstractions;
using ProjectTracker.Application.Dtos;
using ProjectTracker.Application.Mappings;
using ProjectTracker.Domain.Common;

namespace ProjectTracker.Application.Queries.Projects
{
    public sealed record GetProjectByIdQuery(int Id) : IRequest<Result<ViewProjectDto>>;

    public sealed class GetProjectByIdQueryHandler(
        IProjectRepository projectRepository,
        ILogger<GetProjectByIdQuery> logger)
        : IRequestHandler<GetProjectByIdQuery, Result<ViewProjectDto>>
    {
        public async Task<Result<ViewProjectDto>> Handle(GetProjectByIdQuery request, CancellationToken cancellationToken)
        {
            var project = await projectRepository.GetByIdAsync(request.Id, cancellationToken);

            if (project is null)
            {
                logger.LogWarning("Project {ProjectId} not found", request.Id);
                return Result<ViewProjectDto>.Failure("Project not found.");
            }

            logger.LogInformation("Succesfully retrieved project {ProjectId}", request.Id);

            return Result<ViewProjectDto>.Success(project.ToDto());
        }
    }
}
