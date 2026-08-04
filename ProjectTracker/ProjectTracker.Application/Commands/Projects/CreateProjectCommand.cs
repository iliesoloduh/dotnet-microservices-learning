using MediatR;
using Microsoft.Extensions.Logging;
using ProjectTracker.Application.Abstractions;
using ProjectTracker.Application.Dtos;
using ProjectTracker.Application.Mappings;
using ProjectTracker.Domain.Common;

namespace ProjectTracker.Application.Commands.Projects
{
    public sealed record CreateProjectCommand(CreateOrUpdateProjectDto Dto) : IRequest<Result<ViewProjectDto>>;

    public sealed class CreateProjectCommandHandler(
        IProjectRepository projectRepository,
        ILogger<CreateProjectCommand> logger)
        : IRequestHandler<CreateProjectCommand, Result<ViewProjectDto>>
    {
        public async Task<Result<ViewProjectDto>> Handle(CreateProjectCommand request, CancellationToken cancellationToken)
        {
            var project = request.Dto.ToEntity();

            await projectRepository.AddAsync(project, cancellationToken);
            await projectRepository.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Project {ProjectId} created", project.Id);

            return Result<ViewProjectDto>.Success(project.ToDto());
        }
    }
}
