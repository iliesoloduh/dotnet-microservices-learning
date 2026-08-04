namespace ProjectTracker.Application.Abstractions
{
    public interface IUserRepository
    {
        Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);
    }
}
