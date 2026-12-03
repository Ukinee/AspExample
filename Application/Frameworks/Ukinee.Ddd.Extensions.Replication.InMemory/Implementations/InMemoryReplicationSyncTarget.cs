using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Extensions.Replication.Contracts;
using Ukinee.Ddd.Extensions.Versioning.Contracts;
using Ukinee.Ddd.Extensions.Versioning.Domain;
using Ukinee.Ddd.Extensions.Versioning.Local.InMemory.Implementations;

namespace Ukinee.Ddd.Extensions.Replication.InMemory.Implementations;

public class InMemoryReplicationSyncTarget<TIdentifier, TEntity, TTombstone>(VersionedInMemoryState<TIdentifier, TEntity, TTombstone> state) :
    ISyncTarget<TIdentifier, TEntity, TTombstone>
where TIdentifier : struct, IEquatable<TIdentifier>
where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
where TTombstone : ITombstone<TIdentifier, TEntity>
{
    public ValueTask<SyncCursor> GetLastKnownCursor(CancellationToken cancellationToken)
    {
        return ValueTask.FromResult(state.Read(s => s.Cursor));
    }

    public ValueTask ApplyBatch(SyncResponse<TTombstone, TEntity> syncData, CancellationToken cancellationToken)
    {
        state.Write(s =>
            {
                foreach (var entity in syncData.Upsert)
                    s.UpsertVersioned(entity);

                foreach (var tombstone in syncData.Tombstones)
                    s.DeleteVersioned(tombstone);

                s.Cursor = syncData.NextCursor;
            }
        );

        return ValueTask.CompletedTask;
    }

    public ValueTask Upsert(IAsyncEnumerable<TEntity> entities, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public ValueTask Clear(CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
