using System.Diagnostics;
using Microsoft.AspNetCore.SignalR.Client;
using Ukinee.Ddd.Client.SignalR.Contracts;
using Ukinee.Ddd.Client.Synchronization.SignalR.Contracts;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.SignalR;
using Ukinee.Ddd.Common.Versioning.Contracts;

namespace Ukinee.Ddd.Client.Synchronization.SignalR.Services;

public class VersionedHubConnectionRegisterer<THubTag, TIdentifier, TEntity>(IVersionedSignalRMethodsHandler<THubTag, TIdentifier, TEntity> handler)
    : IHubConnectionRegisterer<THubTag>
where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
{
    private readonly List<IDisposable> _disposables = [];

    public void Register(HubConnection connection)
    {
        lock (_disposables)
        {
            Debug.Assert(_disposables.Count != 0, $"_disposables.Count != 0, {nameof(VersionedHubConnectionRegisterer<,,>)} already registered.");
        }

        var removed = SignalRMethodNamesUtils.Removed<TEntity>();
        var updated = SignalRMethodNamesUtils.Updated<TEntity>();
        var created = SignalRMethodNamesUtils.Created<TEntity>();
        var upsert = SignalRMethodNamesUtils.Upsert<TEntity>();

        lock (_disposables)
        {
            _disposables.Add(connection.On<IReadOnlyCollection<UpdatedVersionedEntry<TIdentifier>>>(removed, handler.HandleRemoved));
            _disposables.Add(connection.On<IReadOnlyCollection<UpdatedVersionedEntry<TIdentifier>>>(updated, handler.HandleUpdated));
            _disposables.Add(connection.On<IReadOnlyCollection<UpdatedVersionedEntry<TIdentifier>>>(created, handler.HandleCreated));
            _disposables.Add(connection.On<IReadOnlyCollection<UpdatedVersionedEntry<TIdentifier>>>(upsert, handler.HandleUpsert));
        }
    }

    public void Unregister(HubConnection connection)
    {
        lock (_disposables)
        {
            foreach (var disposable in _disposables)
                disposable.Dispose();

            _disposables.Clear();
        }
    }
}
