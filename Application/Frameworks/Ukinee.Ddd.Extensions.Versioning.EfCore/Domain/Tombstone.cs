using System.Collections.Immutable;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.EntityFeatures.Contracts;
using Ukinee.Ddd.Local.Tombstones;

namespace Ukinee.Ddd.Extensions.Versioning.EfCore.Domain;

public class Tombstone<TIdentifier, TEntity> : IEntityWithVersion
where TEntity : class, IEntityWithVersion<TEntity>, IEntity<TIdentifier>
{
    public static string TableName => $"__Tombstones.{typeof(TEntity).Name}";

    public required long GlobalVersion { get; init; }
    public required int Cursor { get; init; }

    public required Guid Identifier { get; init; }

    public required TombstoneReason Reason { get; init; }
    public ImmutableArray<string>? AccessTags { get; init; }
    public ImmutableArray<string>? RevokedTags { get; init; }

    public required TIdentifier EntityIdentifier { get; init; }
    public required DateTimeOffset DeletedAt { get; init; }
}

