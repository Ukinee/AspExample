using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.EntityFeatures.Contracts;
using Ukinee.Ddd.Extensions.Versioning.Contracts;

namespace Ukinee.Ddd.Extensions.Replication.SignalRNotificationClient.Contracts;

public interface IVersionedSignalRMethodsHandler<THubTag, TIdentifier, TEntity>
where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
{
    public Task HandleUpsert(IReadOnlyCollection<UpdatedVersionedEntry<TIdentifier>> entries);
    public Task HandleCreated(IReadOnlyCollection<UpdatedVersionedEntry<TIdentifier>> entries);
    public Task HandleUpdated(IReadOnlyCollection<UpdatedVersionedEntry<TIdentifier>> entries);
    public Task HandleRemoved(IReadOnlyCollection<UpdatedVersionedEntry<TIdentifier>> entries);
}
