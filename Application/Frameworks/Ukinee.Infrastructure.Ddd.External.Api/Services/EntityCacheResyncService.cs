using Ukinee.Infrastructure.Ddd.Common.Entities;
using Ukinee.Infrastructure.Ddd.Common.EntityFeatures.Contracts;
using Ukinee.Infrastructure.Ddd.Common.LocalCache.Contracts;
using Ukinee.Infrastructure.Ddd.External.Contracts;
using Ukinee.Infrastructure.Ddd.External.Domain;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Infrastructure.Ddd.External.Api.Services;

public class EntityCacheResyncService<TIdentifier, TEntity>(
    IEntityResyncService<TIdentifier, TEntity> resyncService,
    IVersionedEntityCache<TIdentifier, TEntity> cache
) : IEntityCacheResyncService<TIdentifier, TEntity>
where TIdentifier : struct
where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
{
    public async Task Resync(UserContext? userContext, CancellationToken cancellationToken)
    {
        var target = new CacheSyncTarget<TIdentifier, TEntity>(cache);

        await resyncService.CatchUpOrResync(userContext, target, cancellationToken);
    }
}

public class CacheSyncTarget<TIdentifier, TEntity>(IVersionedEntityCache<TIdentifier, TEntity> cache) : IEntitySyncTarget<TIdentifier, TEntity>
where TIdentifier : struct
where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
{
    public Task<SyncCursor> GetLastKnownCursor(CancellationToken cancellationToken)
    {
        return Task.FromResult(cache.LastKnownCursor);
    }

    public Task ApplyBatch(SyncResponse<TIdentifier, TEntity> syncData, CancellationToken cancellationToken)
    {
        cache.MarkNotExists(syncData.Deleted);
        cache.Upsert(syncData.Upsert);
        cache.UpdateCursor(syncData.NextCursor);

        return Task.CompletedTask;
    }

    public async Task Upsert(IAsyncEnumerable<TEntity> entities, CancellationToken cancellationToken)
    {
        await foreach (var entityChunk in entities.Chunk(100).WithCancellation(cancellationToken)) // todo chunks
        {
            cache.Upsert(entityChunk);
        }
    }

    public Task Clear(CancellationToken cancellationToken)
    {
        cache.Clear();

        return Task.CompletedTask;
    }
}
