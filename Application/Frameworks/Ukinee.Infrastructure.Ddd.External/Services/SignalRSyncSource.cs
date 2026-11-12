using Ukinee.Infrastructure.Ddd.Common.Entities;
using Ukinee.Infrastructure.Ddd.Common.EntityFeatures.Contracts;
using Ukinee.Infrastructure.Ddd.External.Api.Domain;
using Ukinee.Infrastructure.Ddd.External.Contracts;
using Ukinee.Infrastructure.SignalR.Client.Contracts;
using Ukinee.Users.Domain.Contracts;

namespace Ukinee.Infrastructure.Ddd.External.Services;

public class SignalRSyncSource<THubTag, TIdentifier, TEntity>(
    IUserContextProvider userContextProvider,
    ICatchUpService<TIdentifier, TEntity> resyncService
) : ISignalRMethodsHandler<THubTag, TIdentifier, TEntity>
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
