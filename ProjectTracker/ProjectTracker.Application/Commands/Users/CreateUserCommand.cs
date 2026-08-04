using MediatR;
using Microsoft.Extensions.Logging;
using ProjectTracker.Application.Abstractions;
using ProjectTracker.Application.Dtos;
using ProjectTracker.Application.Mappings;
using ProjectTracker.Domain.Common;

namespace ProjectTracker.Application.Commands.Users
{
    public sealed record CreateUserCommand(CreateOrUpdateUserDto Dto) : IRequest<Result<ViewUserDto>>;

    public sealed class CreateUserCommandHandler(
        IUserRepository userRepository,
        ILogger<CreateUserCommand> logger)
        : IRequestHandler<CreateUserCommand, Result<ViewUserDto>>
    {
        public async Task<Result<ViewUserDto>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            var emailInUse = await userRepository.ExistsByEmailAsync(request.Dto.Email, cancellationToken: cancellationToken);
            if (emailInUse)
            {
                logger.LogWarning("Email {Email} already in use", request.Dto.Email);
                return Result<ViewUserDto>.Failure("Email already in use.");
            }

            var user = request.Dto.ToEntity();

            await userRepository.AddAsync(user, cancellationToken);
            await userRepository.SaveChangesAsync(cancellationToken);

            logger.LogInformation("User {UserId} created", user.Id);

            return Result<ViewUserDto>.Success(user.ToDto());
        }
    }
}
