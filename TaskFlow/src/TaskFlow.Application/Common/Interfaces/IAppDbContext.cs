using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Common.Interfaces;

public interface IAppDbContext
{
    IQueryable<User> Users { get; }
    void AddUser(User user);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
