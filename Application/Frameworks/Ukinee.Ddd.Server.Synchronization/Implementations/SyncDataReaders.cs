using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Storage.Contracts;
using Ukinee.Ddd.Common.Synchronization.Domain;
using Ukinee.Ddd.Common.Versioning.Contracts;
using Ukinee.Ddd.Server.Synchronization.Contracts;

namespace Ukinee.Ddd.Server.Synchronization.Implementations;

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
