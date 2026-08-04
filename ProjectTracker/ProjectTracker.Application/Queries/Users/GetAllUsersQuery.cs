using MediatR;
using Microsoft.Extensions.Logging;
using ProjectTracker.Application.Abstractions;
using ProjectTracker.Application.Common.Models;
using ProjectTracker.Application.Dtos;
using ProjectTracker.Application.Mappings;

namespace ProjectTracker.Application.Queries.Users
{
    public sealed record GetAllUsersQuery(int PageNumber, int PageSize) : IRequest<PagedResult<ViewUserDto>>;

    public sealed class GetAllUsersQueryHandler(
        IUserRepository userRepository,
        ILogger<GetAllUsersQuery> logger)
        : IRequestHandler<GetAllUsersQuery, PagedResult<ViewUserDto>>
    {
        public async Task<PagedResult<ViewUserDto>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
        {
            var (items, totalCount) = await userRepository.GetAllAsync(
                request.PageNumber,
                request.PageSize,
                cancellationToken);

            logger.LogInformation("Succesfully retrieved {Count} users", items.Count);

            return new PagedResult<ViewUserDto>
            {
                Items = [.. items.Select(u => u.ToDto())],
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalCount = totalCount
            };
        }
    }
}
