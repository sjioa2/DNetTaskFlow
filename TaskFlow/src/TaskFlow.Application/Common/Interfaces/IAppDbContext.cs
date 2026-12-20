using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Common.Interfaces;

public interface IAppDbContext
{
    Task<bool> UserEmailExistsAsync(string email, CancellationToken cancellationToken = default);
    Task<User?> GetUserByIdAsync(Guid id, CancellationToken cancellationToken = default);
    void AddUser(User user);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
