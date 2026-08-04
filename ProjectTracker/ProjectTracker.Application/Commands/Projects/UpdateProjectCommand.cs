using MediatR;
using Microsoft.Extensions.Logging;
using ProjectTracker.Application.Abstractions;
using ProjectTracker.Application.Dtos;
using ProjectTracker.Domain.Common;

namespace ProjectTracker.Application.Commands.Projects
{
    public sealed record UpdateProjectCommand(int Id, CreateOrUpdateProjectDto Dto) : IRequest<Result>;

    public sealed class UpdateProjectCommandHandler(
        IProjectRepository projectRepository,
        ILogger<UpdateProjectCommand> logger)
        : IRequestHandler<UpdateProjectCommand, Result>
    {
        public async Task<Result> Handle(UpdateProjectCommand request, CancellationToken cancellationToken)
        {
            var project = await projectRepository.GetByIdAsync(request.Id, cancellationToken);

            if (project is null)
            {
                logger.LogWarning("Project {ProjectId} not found", request.Id);
                return Result.Failure("Project not found.");
            }

            project.Name = request.Dto.Name;
            project.Description = request.Dto.Description;

            projectRepository.Update(project);
            await projectRepository.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Project {ProjectId} updated", project.Id);

            return Result.Success();
        }
    }
}
