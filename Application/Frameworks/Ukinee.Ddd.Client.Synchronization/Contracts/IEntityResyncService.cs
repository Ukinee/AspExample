using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Synchronization.Domain;
using Ukinee.Ddd.Common.Versioning.Contracts;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Client.Synchronization.Contracts;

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