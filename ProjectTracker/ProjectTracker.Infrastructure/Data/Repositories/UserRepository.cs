using Microsoft.EntityFrameworkCore;
using ProjectTracker.Application.Abstractions;

namespace ProjectTracker.Infrastructure.Data.Repositories
{
    public class UserRepository(ProjectTrackerDbContext dbContext) : IUserRepository
    {
        public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
        {
            return await dbContext.Users.AnyAsync(x => x.Id == id, cancellationToken);
        }
    }
}
