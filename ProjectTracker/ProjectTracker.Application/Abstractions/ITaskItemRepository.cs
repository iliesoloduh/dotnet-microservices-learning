using ProjectTracker.Domain.Entities;

namespace ProjectTracker.Application.Abstractions
{
    public interface ITaskItemRepository
    {
        Task AddAsync(TaskItem taskItem, CancellationToken cancellationToken = default);
        Task<TaskItem?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<(List<TaskItem> Items, int TotalCount)> GetByProjectIdAsync(int projectId, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
        Task<(List<TaskItem> Items, int TotalCount)> GetByAssigneeIdAsync(int userId, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
        void Update(TaskItem taskItem);
        void Delete(TaskItem taskItem);
        Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);
        Task SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
