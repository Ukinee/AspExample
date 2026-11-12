using Microsoft.AspNetCore.SignalR.Client;
using Ukinee.Infrastructure.Ddd.Common.Entities;
using Ukinee.Infrastructure.Ddd.Common.EntityFeatures.Contracts;
using Ukinee.Infrastructure.SignalR.Client.Contracts;
using Ukinee.Infrastructure.SignalR.Common;

namespace Ukinee.Infrastructure.SignalR.Client.Services;

public class HubConnectionRegisterer<THubTag, TIdentifier, TEntity>(
    ISignalRMethodsHandler<THubTag, TIdentifier, TEntity> handler
) : IHubConnectionRegisterer<THubTag>
where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
{
    public void Register(HubConnection connection)
    {
        var removed = SignalRMethodNamesUtils.Removed<TEntity>();
        var updated = SignalRMethodNamesUtils.Updated<TEntity>();
        var created = SignalRMethodNamesUtils.Created<TEntity>();
        var upsert = SignalRMethodNamesUtils.Upsert<TEntity>();

        connection.On<IReadOnlyCollection<UpdatedVersionedEntry<TIdentifier>>>(removed, handler.HandleRemoved);
        connection.On<IReadOnlyCollection<UpdatedVersionedEntry<TIdentifier>>>(updated, handler.HandleUpdated);
        connection.On<IReadOnlyCollection<UpdatedVersionedEntry<TIdentifier>>>(created, handler.HandleCreated);
        connection.On<IReadOnlyCollection<UpdatedVersionedEntry<TIdentifier>>>(upsert, handler.HandleUpsert);
    }

    public void Unregister(HubConnection connection)
    {
        var removed = SignalRMethodNamesUtils.Removed<TEntity>();
        var updated = SignalRMethodNamesUtils.Updated<TEntity>();
        var created = SignalRMethodNamesUtils.Created<TEntity>();
        var upsert = SignalRMethodNamesUtils.Upsert<TEntity>();

        connection.Remove(removed);
        connection.Remove(updated);
        connection.Remove(created);
        connection.Remove(upsert);
    }
}
