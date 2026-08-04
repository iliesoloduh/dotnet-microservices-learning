using Microsoft.EntityFrameworkCore;
using ProjectTracker.Application.Abstractions;
using ProjectTracker.Domain.Entities;

namespace ProjectTracker.Infrastructure.Data.Repositories
{
    public class UserRepository(ProjectTrackerDbContext dbContext) : IUserRepository
    {
        public async Task AddAsync(User user, CancellationToken cancellationToken = default)
        {
            await dbContext.Users.AddAsync(user, cancellationToken);
        }

        public void Delete(User user)
        {
            dbContext.Users.Remove(user);
        }

        public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
        {
            return await dbContext.Users.AnyAsync(u => u.Id == id, cancellationToken);
        }

        public async Task<bool> ExistsByEmailAsync(string email, int? excludingUserId = null, CancellationToken cancellationToken = default)
        {
            var normalizedEmail = email.ToLowerInvariant();

            return await dbContext.Users.AnyAsync(u => u.Email.ToLower() == normalizedEmail && u.Id != excludingUserId, cancellationToken);
        }

        public async Task<(List<User> Items, int TotalCount)> GetAllAsync(
            int pageNumber, int pageSize, CancellationToken cancellationToken = default)
        {
            var query = dbContext.Users.OrderBy(u => u.Id);
            var totalCount = await query.CountAsync(cancellationToken);
            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (items, totalCount);
        }

        public async Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await dbContext.Users.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        public void Update(User user)
        {
            dbContext.Users.Update(user);
        }
    }
}
