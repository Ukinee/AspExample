using MediatR;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.EventBuses.Events;

namespace Ukinee.Ddd.Common.EventBuses.Receivers;

public abstract class ClientDomainEventReceiverBase<TIdentifier, TEntity> :
    INotificationHandler<CreatedDomainEvent<TIdentifier, TEntity>>,
    INotificationHandler<UpdatedDomainEvent<TIdentifier, TEntity>>,
    INotificationHandler<DeletedClientDomainEvent<TIdentifier, TEntity>>
where TEntity : IEntity<TIdentifier>
{
    public async Task Handle(CreatedDomainEvent<TIdentifier, TEntity> notification, CancellationToken cancellationToken)
    {
        await OnCreated(notification.Entities, cancellationToken);
    }

    public async Task Handle(UpdatedDomainEvent<TIdentifier, TEntity> notification, CancellationToken cancellationToken)
    {
        await OnUpdated(notification.Updates, cancellationToken);
    }

    public async Task Handle(DeletedClientDomainEvent<TIdentifier, TEntity> notification, CancellationToken cancellationToken)
    {
        await OnRemoved(notification.DeletedIdentifiers, cancellationToken);
    }


    protected abstract Task OnCreated(IReadOnlyCollection<TEntity> entities, CancellationToken cancellationToken);
    protected abstract Task OnUpdated(IReadOnlyCollection<UpdateResult<TEntity>> updates, CancellationToken cancellationToken);
    protected abstract Task OnRemoved(IReadOnlyCollection<TIdentifier> identifiers, CancellationToken cancellationToken);
}
