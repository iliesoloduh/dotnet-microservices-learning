using ProjectTracker.Domain.Entities;

namespace ProjectTracker.Application.Abstractions
{
    public interface IUserRepository
    {
        Task AddAsync(User user, CancellationToken cancellationToken = default);
        void Delete(User user);
        void Update(User user);
        Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<(List<User> Items, int TotalCount)> GetAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
        Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);
        Task SaveChangesAsync(CancellationToken cancellationToken = default);
        Task<bool> ExistsByEmailAsync(string email, int? excludingUserId = null, CancellationToken cancellationToken = default);
    }
}
