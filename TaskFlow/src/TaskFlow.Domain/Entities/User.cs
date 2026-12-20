using TaskFlow.Domain.Enums;
using TaskFlow.Domain.Exceptions;
using TaskFlow.Domain.ValueObjects;

namespace TaskFlow.Domain.Entities;

public sealed class User
{
    private User() { }

    public Guid Id { get; private init; }
    public required string Email { get; set; }
    public required string DisplayName { get; set; }
    public required string PasswordHash { get; set; }
    public UserRole Role { get; private set; }
    public UserStatus Status { get; private set; }
    public UserPreferences Preferences { get; set; } = new()
    {
        TimeZone = "UTC",
        Locale = "en-US",
        Theme = "system"
    };
    public NotificationSettings Notifications { get; set; } = new();
    public UserMetadata Metadata { get; set; } = null!;

    public static User Create(string email, string displayName, string passwordHash)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        ArgumentException.ThrowIfNullOrWhiteSpace(displayName);
        ArgumentException.ThrowIfNullOrWhiteSpace(passwordHash);

        var now = DateTimeOffset.UtcNow;
        return new User
        {
            Id = Guid.CreateVersion7(),
            Email = email.Trim().ToLowerInvariant(),
            DisplayName = displayName.Trim(),
            PasswordHash = passwordHash,
            Role = UserRole.User,
            Status = UserStatus.Active,
            Metadata = new UserMetadata { CreatedAt = now, UpdatedAt = now }
        };
    }

    public void Suspend()
    {
        if (Status == UserStatus.Suspended)
        {
            throw new DomainException("The user is already suspended.");
        }

        Status = UserStatus.Suspended;
    }
}
