namespace TaskFlow.Domain.ValueObjects;

public sealed record UserMetadata
{
    public required DateTimeOffset CreatedAt { get; init; }
    public required DateTimeOffset UpdatedAt { get; init; }
}
