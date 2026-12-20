namespace TaskFlow.Domain.ValueObjects;

public sealed record UserPreferences
{
    public required string TimeZone { get; init; }
    public required string Locale { get; init; }
    public required string Theme { get; init; }
}
