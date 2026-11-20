using MediatR;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.EventBuses.Events;

namespace Ukinee.Ddd.Common.EventBuses.Receivers;

public abstract class LocalDomainEventReceiverBase<TIdentifier, TEntity> :
    INotificationHandler<CreatedDomainEvent<TIdentifier, TEntity>>,
    INotificationHandler<UpdatedDomainEvent<TIdentifier, TEntity>>,
    INotificationHandler<DeletedDomainEvent<TIdentifier, TEntity>>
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

    public async Task Handle(DeletedDomainEvent<TIdentifier, TEntity> notification, CancellationToken cancellationToken)
    {
        await OnRemoved(notification.Entities, cancellationToken);
    }

    protected abstract Task OnCreated(IReadOnlyCollection<TEntity> entities, CancellationToken cancellationToken);
    protected abstract Task OnUpdated(IReadOnlyCollection<UpdateResult<TEntity>> updateInfos, CancellationToken cancellationToken);
    protected abstract Task OnRemoved(IReadOnlyCollection<TEntity> identifiers, CancellationToken cancellationToken);
}