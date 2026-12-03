using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Extensions.Versioning.Contracts;
using Ukinee.Ddd.Extensions.Versioning.Domain;
using Ukinee.Ddd.Extensions.Versioning.Local.Contracts;
using Ukinee.Ddd.Local.Contracts;

namespace Ukinee.Ddd.Extensions.Versioning.Local.Implementations;

public class TombstoneSyncDataReader<TIdentifier, TEntity>(
    ITombstoneReader<TIdentifier, TEntity> tombstoneReader,
    ILocalReader<TIdentifier, TEntity> localReader
) : SyncDataReaderBase<TIdentifier, TEntity, Tombstone<TIdentifier, TEntity>>(tombstoneReader, localReader)
where TEntity : class, IEntityWithVersion<TEntity>, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
{
    protected override Tombstone<TIdentifier, TEntity> ToTombstone(Tombstone<TIdentifier, TEntity> tombstone) =>
        tombstone;
}

public class SimpleTombstoneSyncDataReader<TIdentifier, TEntity>(
    ITombstoneReader<TIdentifier, TEntity> tombstoneReader,
    ILocalReader<TIdentifier, TEntity> localReader
) : SyncDataReaderBase<TIdentifier, TEntity, SimpleTombstone<TIdentifier, TEntity>>(tombstoneReader, localReader)
where TEntity : class, IEntityWithVersion<TEntity>, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
{
    protected override SimpleTombstone<TIdentifier, TEntity> ToTombstone(Tombstone<TIdentifier, TEntity> tombstone) =>
        new SimpleTombstone<TIdentifier, TEntity>(tombstone.EntityIdentifier, tombstone.GlobalVersion, tombstone.Cursor);
}
