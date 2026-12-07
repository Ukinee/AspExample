using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Client.Synchronization.Contracts;

public interface ICatchUpService<TIdentifier, TEntity>
{
    public Task CatchUp(UserContext? userContext, CancellationToken cancellationToken);
    public Task CatchUp(UserContext? userContext, long globalVersion, CancellationToken cancellationToken);
}