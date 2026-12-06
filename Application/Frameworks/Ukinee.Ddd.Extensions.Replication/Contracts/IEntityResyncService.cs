using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Extensions.Versioning.Contracts;
using Ukinee.Ddd.Extensions.Versioning.Domain;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Extensions.Replication.Contracts;

public interface IEntityResyncService<TIdentifier, TEntity, TTombstone>
where TIdentifier : struct
where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
where TTombstone : ITombstone<TIdentifier, TEntity>
{
    public Task CatchUp<TTarget>(UserContext? userContext, TTarget target, CancellationToken cancellationToken)
    where TTarget : ISyncTarget<TIdentifier, TEntity, TTombstone>;

    public Task ClearAndResync<TTarget>(UserContext? userContext, TTarget target, CancellationToken cancellationToken)
    where TTarget : ISyncTarget<TIdentifier, TEntity, TTombstone>;
}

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
