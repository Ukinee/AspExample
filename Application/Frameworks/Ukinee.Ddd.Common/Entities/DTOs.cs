namespace Ukinee.Ddd.Common.Entities;

public record SearchByIdsRequest<TIdentifier>
{
    public required IReadOnlyList<TIdentifier> Identifiers { get; init; }
}

public record EnsureExistsRequest<TIdentifier, TPayload>
{
    public required TIdentifier Identifier { get; init; }
    public required TPayload Payload { get; init; }
}

public record UpdateEntityRequest<TIdentifier, TPayload>
{
    public required TIdentifier Identifier { get; init; }
    public required TPayload Payload { get; init; }
}

public readonly record struct UpdatedEntry<TIdentifier>(TIdentifier Identifier);