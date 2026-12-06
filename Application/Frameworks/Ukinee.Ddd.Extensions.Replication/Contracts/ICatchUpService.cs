using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Extensions.Versioning.Contracts;
using Ukinee.Ddd.Extensions.Versioning.Domain;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Extensions.Replication.Contracts;

public interface ICatchUpService<TIdentifier, TEntity>
{
    public Task CatchUp(UserContext? userContext, CancellationToken cancellationToken);
    public Task CatchUp(UserContext? userContext, long globalVersion, CancellationToken cancellationToken);
}

public class CatchUpService<TIdentifier, TEntity, TTombstone>(IServiceScopeFactory serviceProvider) : ICatchUpService<TIdentifier, TEntity>
where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
where TIdentifier : struct
where TTombstone : ITombstone<TIdentifier, TEntity>
{
    public Task CatchUp(UserContext? userContext, CancellationToken cancellationToken)
    {
        return CatchUp(userContext, long.MaxValue, cancellationToken);
    }

    public async Task CatchUp(UserContext? userContext, long globalVersion, CancellationToken cancellationToken)
    {
        using var scope = serviceProvider.CreateScope();

        var syncTarget = scope.ServiceProvider.GetRequiredService<ISyncTarget<TIdentifier, TEntity, TTombstone>>();
        var resyncService = scope.ServiceProvider.GetRequiredService<IEntityResyncService<TIdentifier, TEntity, TTombstone>>();

        var cursor = await syncTarget.GetLastKnownCursor(cancellationToken);

        if (cursor.GlobalVersion > globalVersion)
            return;

        await resyncService.CatchUp(userContext, syncTarget, cancellationToken);
    }
}
