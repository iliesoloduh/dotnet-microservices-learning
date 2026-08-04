using MediatR;
using Microsoft.Extensions.Logging;
using ProjectTracker.Application.Abstractions;
using ProjectTracker.Domain.Common;

namespace ProjectTracker.Application.Commands.Projects
{
    public sealed record DeleteProjectCommand(int Id) : IRequest<Result>;

    public sealed class DeleteProjectCommandHandler(
        IProjectRepository projectRepository,
        ILogger<DeleteProjectCommand> logger)
        : IRequestHandler<DeleteProjectCommand, Result>
    {
        public async Task<Result> Handle(DeleteProjectCommand request, CancellationToken cancellationToken)
        {
            var project = await projectRepository.GetByIdAsync(request.Id, cancellationToken);

            if (project is null)
            {
                logger.LogWarning("Project {ProjectId} not found", request.Id);
                return Result.Failure("Project not found.");
            }

            projectRepository.Delete(project);
            await projectRepository.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Project {ProjectId} deleted", request.Id);

            return Result.Success();
        }
    }
}
