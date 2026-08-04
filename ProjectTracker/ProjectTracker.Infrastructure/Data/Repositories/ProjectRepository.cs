using Microsoft.EntityFrameworkCore;
using ProjectTracker.Application.Abstractions;
using ProjectTracker.Domain.Entities;

namespace ProjectTracker.Infrastructure.Data.Repositories
{
    public class ProjectRepository(ProjectTrackerDbContext dbContext) : IProjectRepository
    {
        public async Task AddAsync(Project project, CancellationToken cancellationToken = default)
        {
            await dbContext.Projects.AddAsync(project, cancellationToken);
        }

        public void Delete(Project project)
        {
            dbContext.Projects.Remove(project);
        }

        public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
        {
            return await dbContext.Projects.AnyAsync(p => p.Id == id, cancellationToken);
        }

        public async Task<(List<Project> Items, int TotalCount)> GetAllAsync(
            int pageNumber, int pageSize, CancellationToken cancellationToken = default)
        {
            var query = dbContext.Projects.OrderBy(p => p.Id);
            var totalCount = await query.CountAsync(cancellationToken);
            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (items, totalCount);
        }

        public async Task<Project?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await dbContext.Projects.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        }

        public void Update(Project project)
        {
            dbContext.Projects.Update(project);
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
