using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.Common.Interfaces;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options)
    : DbContext(options), IAppDbContext
{
    public DbSet<User> UsersSet => Set<User>();

    public Task<bool> UserEmailExistsAsync(
        string email,
        CancellationToken cancellationToken = default) =>
        UsersSet.AsNoTracking().AnyAsync(user => user.Email == email, cancellationToken);

    public Task<User?> GetUserByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default) =>
        UsersSet.AsNoTracking().SingleOrDefaultAsync(user => user.Id == id, cancellationToken);

    public void AddUser(User user) => UsersSet.Add(user);

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("task_flow");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
