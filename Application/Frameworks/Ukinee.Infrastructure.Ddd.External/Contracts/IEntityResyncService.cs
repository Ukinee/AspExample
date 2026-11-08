using Ukinee.Infrastructure.Ddd.Common.Entities;
using Ukinee.Infrastructure.Ddd.Common.EntityFeatures.Contracts;
using Ukinee.Infrastructure.Ddd.External.Domain;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Infrastructure.Ddd.External.Contracts;

public interface IEntityCacheResyncService
{
    public Task Resync(UserContext? userContext, CancellationToken cancellationToken);
}

public interface IEntityCacheResyncService<out TIdentifier, out TEntity> : IEntityCacheResyncService;

public interface IEntityResyncService<TIdentifier, TEntity>
where TIdentifier : struct
where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
{
    public Task CatchUpOrResync<TTarget>(UserContext? userContext, TTarget target, CancellationToken cancellationToken)
    where TTarget : IEntitySyncTarget<TIdentifier, TEntity>;

    public Task CatchUp<TTarget>(UserContext? userContext, TTarget target, CancellationToken cancellationToken)
    where TTarget : IEntitySyncTarget<TIdentifier, TEntity>;

    public Task ClearAndResync<TTarget>(UserContext? userContext, TTarget target, CancellationToken cancellationToken)
    where TTarget : IEntitySyncTarget<TIdentifier, TEntity>;
}

public interface IEntitySyncTarget<TIdentifier, TEntity>
where TIdentifier : struct
where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
{
    public Task<SyncCursor> GetLastKnownCursor(CancellationToken cancellationToken);

    public Task ApplyBatch(SyncResponse<TIdentifier, TEntity> syncData, CancellationToken cancellationToken);
    public Task Upsert(IAsyncEnumerable<TEntity> entities, CancellationToken cancellationToken);
    public Task Clear(CancellationToken cancellationToken);
}
