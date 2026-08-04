using ProjectTracker.Domain.Entities;

namespace ProjectTracker.Application.Abstractions
{
    public interface IProjectRepository
    {
        Task AddAsync(Project project, CancellationToken cancellationToken = default);
        void Delete(Project project);
        void Update(Project project);
        Task<Project?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<(List<Project> Items, int TotalCount)> GetAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
        Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);
        Task SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
