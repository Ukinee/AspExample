using System.Collections.Immutable;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Extensions.Versioning.Contracts;

namespace Ukinee.Ddd.Extensions.Versioning.Domain;

public interface ITombstone<TIdentifier, TEntity> : IEntityWithVersion
where TEntity : IEntityWithVersion<TEntity>, IEntity<TIdentifier>
{
    public TIdentifier EntityIdentifier { get; }
}

public record Tombstone<TIdentifier, TEntity> : ITombstone<TIdentifier, TEntity>
where TEntity : class, IEntityWithVersion<TEntity>, IEntity<TIdentifier>
{
    public static string TableName => $"__Tombstones.{typeof(TEntity).Name}";

    public required long GlobalVersion { get; init; }
    public required int Cursor { get; init; }

    public required Guid Identifier { get; init; }

    public required TombstoneReason Reason { get; init; }
    public required IReadOnlyCollection<TombstoneTag> Tags { get; init; }

    public required TIdentifier EntityIdentifier { get; init; }
    public required DateTimeOffset DeletedAt { get; init; }
}

public enum  TombstoneReason
{
    Deleted,
    AccessRevoked,
}

public enum TombstoneTagKind : byte
{
    Access,
    Revoked,
}

public sealed class TombstoneTag
{
    public const string FeatureName = "Tombstone";
    
    public required string TagKey { get; init; }
    public required TombstoneTagKind Kind { get; init; }
}

public record SimpleTombstone<TIdentifier, TEntity>(TIdentifier EntityIdentifier, long GlobalVersion, int Cursor) : ITombstone<TIdentifier, TEntity>
where TEntity : IEntityWithVersion<TEntity>, IEntity<TIdentifier>;
