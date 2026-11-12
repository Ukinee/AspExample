using Ukinee.Infrastructure.Ddd.Common.Entities;
using Ukinee.Infrastructure.Ddd.Common.EntityFeatures.Contracts;
using Ukinee.Infrastructure.Ddd.External.Domain;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Infrastructure.Ddd.External.Contracts;

public interface IEntityResyncService<TIdentifier, TEntity>
where TIdentifier : struct
where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
{
    public Task CatchUp<TTarget>(UserContext? userContext, TTarget target, CancellationToken cancellationToken)
    where TTarget : IEntitySyncTarget<TIdentifier, TEntity>;

    public Task ClearAndResync<TTarget>(UserContext? userContext, TTarget target, CancellationToken cancellationToken)
    where TTarget : IEntitySyncTarget<TIdentifier, TEntity>;
}

public interface IEntitySyncTarget<TIdentifier, TEntity>
where TIdentifier : struct
where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
{
    public ValueTask<SyncCursor> GetLastKnownCursor(CancellationToken cancellationToken);

    public ValueTask ApplyBatch(SyncResponse<TIdentifier, TEntity> syncData, CancellationToken cancellationToken);
    public ValueTask Upsert(IAsyncEnumerable<TEntity> entities, CancellationToken cancellationToken);
    public ValueTask Clear(CancellationToken cancellationToken);
}
