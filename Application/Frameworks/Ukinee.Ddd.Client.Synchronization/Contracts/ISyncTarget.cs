using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Synchronization.Domain;
using Ukinee.Ddd.Common.Versioning.Contracts;

namespace Ukinee.Ddd.Client.Synchronization.Contracts;

public interface ISyncTarget<TIdentifier, TEntity, TTombstone>
where TIdentifier : struct
where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
where TTombstone : ITombstone<TIdentifier, TEntity>
{
    public ValueTask<SyncCursor> GetLastKnownCursor(CancellationToken cancellationToken);

    public ValueTask ApplyBatch(SyncResponse<TTombstone, TEntity> syncData, CancellationToken cancellationToken);
    public ValueTask Upsert(IAsyncEnumerable<TEntity> entities, CancellationToken cancellationToken);
    public ValueTask Clear(CancellationToken cancellationToken);
}
