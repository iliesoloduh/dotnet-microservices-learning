using MediatR;
using Microsoft.Extensions.Logging;
using ProjectTracker.Application.Abstractions;
using ProjectTracker.Application.Dtos;
using ProjectTracker.Domain.Common;

namespace ProjectTracker.Application.Commands.Users
{
    public sealed record UpdateUserCommand(int Id, CreateOrUpdateUserDto Dto) : IRequest<Result>;

    public sealed class UpdateUserCommandHandler(
        IUserRepository userRepository,
        ILogger<UpdateUserCommand> logger)
        : IRequestHandler<UpdateUserCommand, Result>
    {
        public async Task<Result> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            var user = await userRepository.GetByIdAsync(request.Id, cancellationToken);

            if (user is null)
            {
                logger.LogWarning("User {UserId} not found", request.Id);
                return Result.Failure("User not found.");
            }

            var emailInUse = await userRepository.ExistsByEmailAsync(request.Dto.Email, request.Id, cancellationToken);
            if (emailInUse)
            {
                logger.LogWarning("Email {Email} already in use", request.Dto.Email);
                return Result.Failure("Email already in use.");
            }

            user.Name = request.Dto.Name;
            user.Email = request.Dto.Email;

            userRepository.Update(user);
            await userRepository.SaveChangesAsync(cancellationToken);

            logger.LogInformation("User {UserId} updated", request.Id);

            return Result.Success();
        }
    }
}
