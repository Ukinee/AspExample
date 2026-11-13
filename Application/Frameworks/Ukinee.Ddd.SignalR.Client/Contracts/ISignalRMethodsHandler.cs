using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.EntityFeatures.Contracts;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.SignalR.Client.Contracts;

public interface ISignalRMethodsHandler<THubTag, TIdentifier, TEntity>
where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
{
    public Task HandleUpsert(IReadOnlyCollection<UpdatedVersionedEntry<TIdentifier>> entries);
    public Task HandleCreated(IReadOnlyCollection<UpdatedVersionedEntry<TIdentifier>> entries);
    public Task HandleUpdated(IReadOnlyCollection<UpdatedVersionedEntry<TIdentifier>> entries);
    public Task HandleRemoved(IReadOnlyCollection<UpdatedVersionedEntry<TIdentifier>> entries);
}
