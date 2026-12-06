using Ukinee.Ddd.Common.Entities;

namespace Ukinee.Ddd.Server.SignalR.Contracts;

public interface ISignalRSink<TIdentifier, in TEntity>
where TEntity : IEntity<TIdentifier>
{
    public Task NotifyCreation(IReadOnlyCollection<TEntity> entities);
    public Task NotifyUpdate(IReadOnlyCollection<TEntity> entities);
    public Task NotifyRemoval(IReadOnlyCollection<TEntity> entities);
}
