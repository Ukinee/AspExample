using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.EntityFeatures.Contracts;
using Ukinee.Ddd.Extensions.Replication.Contracts;
using Ukinee.Ddd.Extensions.Replication.SignalR.Contracts;
using Ukinee.Ddd.Extensions.Versioning.Contracts;
using Ukinee.Ddd.External.Api.Domain;
using Ukinee.Users.Domain.Contracts;

namespace Ukinee.Ddd.Extensions.Replication.SignalR.Services;

public class VersionedSignalRSyncSource<THubTag, TIdentifier, TEntity>(
    IUserContextProvider userContextProvider,
    ICatchUpService<TIdentifier, TEntity> resyncService
) : IVersionedSignalRMethodsHandler<THubTag, TIdentifier, TEntity>
where TIdentifier : IRouteParams
where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
{
    public async Task HandleUpsert(IReadOnlyCollection<UpdatedVersionedEntry<TIdentifier>> entries) =>
        await Resync(entries, CancellationToken.None);

    public async Task HandleCreated(IReadOnlyCollection<UpdatedVersionedEntry<TIdentifier>> entries) =>
        await Resync(entries, CancellationToken.None);

    public async Task HandleUpdated(IReadOnlyCollection<UpdatedVersionedEntry<TIdentifier>> entries) =>
        await Resync(entries, CancellationToken.None);

    public async Task HandleRemoved(IReadOnlyCollection<UpdatedVersionedEntry<TIdentifier>> entries) =>
        await Resync(entries, CancellationToken.None);

    private async Task Resync(IReadOnlyCollection<UpdatedVersionedEntry<TIdentifier>> entries, CancellationToken cancellationToken)
    {
        var userContext = userContextProvider.GetActiveUserContext();
        var maxGlobalVersion = entries.Max(x => x.GlobalVersion);

        await resyncService.CatchUp(userContext, maxGlobalVersion, cancellationToken);
    }
}
