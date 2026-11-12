using System.Collections.Immutable;
using Ukinee.Infrastructure.Ddd.Common.Entities;
using Ukinee.Infrastructure.Ddd.Common.EntityFeatures.Contracts;

namespace Ukinee.Infrastructure.Ddd.Local.Tombstones;

public class Tombstone<TIdentifier, TEntity> : IEntityWithVersion
where TEntity : class, IEntityWithVersion<TEntity>, IEntity<TIdentifier>
{
    public static string TableName => $"__Tombstones.{typeof(TEntity).Name}";

    public required long GlobalVersion { get; init; }
    public required int Cursor { get; init; }

    public required Guid Identifier { get; init; }

    public required TombstoneReason Reason { get; init; }
    
    public required ImmutableArray<string> AccessSnapshot { get; init; }

    public required TIdentifier EntityIdentifier { get; init; }
    public required DateTimeOffset DeletedAt { get; init; }
}

