using MediatR;
using Microsoft.Extensions.Logging;
using ProjectTracker.Application.Abstractions;
using ProjectTracker.Application.Dtos;
using ProjectTracker.Application.Mappings;
using ProjectTracker.Domain.Common;
using ProjectTracker.Domain.Entities;

namespace ProjectTracker.Application.Queries.Users
{
    public sealed record GetUserByIdQuery(int Id) : IRequest<Result<ViewUserDto>>;

    public sealed class GetUserByIdQueryHandler(
        IUserRepository userRepository,
        ILogger<GetUserByIdQuery> logger)
        : IRequestHandler<GetUserByIdQuery, Result<ViewUserDto>>
    {
        public async Task<Result<ViewUserDto>> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            var user = await userRepository.GetByIdAsync(request.Id, cancellationToken);

            if (user is null)
            {
                logger.LogWarning("User {UserId} not found", request.Id);
                return Result<ViewUserDto>.Failure("User not found.");
            }

            logger.LogInformation("Succesfully retrieved user {UserId}", request.Id);

            return Result<ViewUserDto>.Success(user.ToDto());
        }
    }
}
