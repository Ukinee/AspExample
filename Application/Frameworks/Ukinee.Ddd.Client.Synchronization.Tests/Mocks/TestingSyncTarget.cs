using Ukinee.Ddd.Client.Synchronization.Contracts;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Synchronization.Domain;
using Ukinee.Ddd.Common.Versioning.Contracts;

namespace Ukinee.Ddd.Client.Synchronization.Tests.Mocks;

public class TestingSyncTarget<TIdentifier, TEntity, TTombstone> : ISyncTarget<TIdentifier, TEntity, TTombstone>
where TTombstone : ITombstone<TIdentifier, TEntity>
where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
where TIdentifier : struct
{
    public SyncCursor SyncCursor { get; set; }
    public List<SyncResponse<TTombstone, TEntity>> SyncDatas { get; } = [];

    public ValueTask<SyncCursor> GetLastKnownCursor(CancellationToken cancellationToken)
    {
        return ValueTask.FromResult(SyncCursor);
    }

    public ValueTask ApplyBatch(SyncResponse<TTombstone, TEntity> syncData, CancellationToken cancellationToken)
    {
        SyncDatas.Add(syncData);
        SyncCursor = syncData.NextCursor;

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
