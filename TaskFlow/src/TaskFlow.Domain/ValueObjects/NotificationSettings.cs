namespace TaskFlow.Domain.ValueObjects;

public sealed record NotificationSettings
{
    public bool EmailEnabled { get; init; } = true;
    public bool PushEnabled { get; init; } = true;
}
