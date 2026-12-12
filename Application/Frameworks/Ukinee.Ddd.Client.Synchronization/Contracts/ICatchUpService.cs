using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Versioning.Contracts;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Client.Synchronization.Contracts;

public interface ICatchUpService<TIdentifier, TEntity>
where TIdentifier : struct, IEquatable<TIdentifier>
where TEntity : IEntity<TIdentifier>, IEntityWithVersion<TEntity>
{
    public Task CatchUp(UserContext? userContext, CancellationToken cancellationToken);
    public Task CatchUp(UserContext? userContext, long globalVersion, CancellationToken cancellationToken);
}