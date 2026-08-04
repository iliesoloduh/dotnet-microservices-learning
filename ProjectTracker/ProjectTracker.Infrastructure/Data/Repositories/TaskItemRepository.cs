using Microsoft.EntityFrameworkCore;
using ProjectTracker.Application.Abstractions;
using ProjectTracker.Domain.Entities;

namespace ProjectTracker.Infrastructure.Data.Repositories
{
    public class TaskItemRepository(ProjectTrackerDbContext dbContext) : ITaskItemRepository
    {
        public async Task AddAsync(TaskItem taskItem, CancellationToken cancellationToken = default)
        {
            await dbContext.TaskItems.AddAsync(taskItem, cancellationToken);
        }

        public void Delete(TaskItem taskItem)
        {
            dbContext.TaskItems.Remove(taskItem);
        }

        public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
        {
            return await dbContext.TaskItems.AnyAsync(t => t.Id == id, cancellationToken);
        }

        public async Task<(List<TaskItem> Items, int TotalCount)> GetByAssigneeIdAsync(
            int userId, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
        {
            var query = dbContext.TaskItems
                .Where(t => t.AssigneeId == userId)
                .OrderBy(t => t.Id);

            var totalCount = await query.CountAsync(cancellationToken);
            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (items, totalCount);
        }

        public async Task<TaskItem?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await dbContext.TaskItems.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
        }

        public async Task<(List<TaskItem> Items, int TotalCount)> GetByProjectIdAsync(
            int projectId, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
        {
            var query = dbContext.TaskItems
                .Where(t => t.ProjectId == projectId)
                .OrderBy(t => t.Id);

            var totalCount = await query.CountAsync(cancellationToken);
            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (items, totalCount);
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        public void Update(TaskItem taskItem)
        {
            dbContext.TaskItems.Update(taskItem);
        }
    }
}
