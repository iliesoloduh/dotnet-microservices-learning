using MediatR;
using Microsoft.Extensions.Logging;
using ProjectTracker.Application.Abstractions;
using ProjectTracker.Domain.Common;

namespace ProjectTracker.Application.Commands.Users
{
    public sealed record DeleteUserCommand(int Id) : IRequest<Result>;

    public sealed class DeleteUserCommandHandler(
        IUserRepository userRepository,
        ILogger<DeleteUserCommand> logger)
        : IRequestHandler<DeleteUserCommand, Result>
    {
        public async Task<Result> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
        {
            var user = await userRepository.GetByIdAsync(request.Id, cancellationToken);

            if (user is null)
            {
                logger.LogWarning("User {UserId} not found", request.Id);
                return Result.Failure("User not found.");
            }

            userRepository.Delete(user);
            await userRepository.SaveChangesAsync(cancellationToken);

            logger.LogInformation("User {UserId} deleted", request.Id);

            return Result.Success();
        }
    }
}
