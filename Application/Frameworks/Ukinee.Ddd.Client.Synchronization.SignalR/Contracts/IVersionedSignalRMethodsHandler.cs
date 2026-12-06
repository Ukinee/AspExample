using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Versioning.Contracts;

namespace Ukinee.Ddd.Client.Synchronization.SignalR.Contracts;

public interface IVersionedSignalRMethodsHandler<THubTag, TIdentifier, TEntity>
where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
{
    public Task HandleUpsert(IReadOnlyCollection<UpdatedVersionedEntry<TIdentifier>> entries);
    public Task HandleCreated(IReadOnlyCollection<UpdatedVersionedEntry<TIdentifier>> entries);
    public Task HandleUpdated(IReadOnlyCollection<UpdatedVersionedEntry<TIdentifier>> entries);
    public Task HandleRemoved(IReadOnlyCollection<UpdatedVersionedEntry<TIdentifier>> entries);
}
