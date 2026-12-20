using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Infrastructure.Persistence.Configurations;

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");
        builder.HasKey(user => user.Id);

        builder.Property(user => user.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(user => user.Email).HasColumnName("email").HasMaxLength(320).IsRequired();
        builder.HasAlternateKey(user => user.Email).HasName("UQ_users_email");
        builder.Property(user => user.DisplayName).HasColumnName("display_name").HasMaxLength(100).IsRequired();
        builder.Property(user => user.PasswordHash).HasColumnName("password_hash").HasMaxLength(512).IsRequired();
        builder.Property(user => user.Role).HasColumnName("role").IsRequired();
        builder.Property(user => user.Status).HasColumnName("status").IsRequired();

        builder.OwnsOne(user => user.Preferences, preferences =>
        {
            preferences.Property(value => value.TimeZone).HasColumnName("time_zone").HasMaxLength(100);
            preferences.Property(value => value.Locale).HasColumnName("locale").HasMaxLength(35);
            preferences.Property(value => value.Theme).HasColumnName("theme").HasMaxLength(35);
        });

        builder.OwnsOne(user => user.Notifications, notifications =>
        {
            notifications.Property(value => value.EmailEnabled).HasColumnName("email_notifications_enabled");
            notifications.Property(value => value.PushEnabled).HasColumnName("push_notifications_enabled");
        });

        builder.OwnsOne(user => user.Metadata, metadata =>
        {
            metadata.Property(value => value.CreatedAt).HasColumnName("created_at");
            metadata.Property(value => value.UpdatedAt).HasColumnName("updated_at");
        });
    }
}
