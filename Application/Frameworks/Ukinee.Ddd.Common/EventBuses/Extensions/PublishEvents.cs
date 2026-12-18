using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.EventBus.Contracts;
using Ukinee.Ddd.Common.EventBuses.Events;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Common.EventBuses.Extensions;

public static class EventBusExtensions
{
    extension(INotificationDispatcher bus)
    {
        public Task PublishCreatedEvent<TIdentifier, TEntity>(UserContext userContext, IReadOnlyCollection<TEntity> entities, CancellationToken cancellation)
        where TEntity : IEntity<TIdentifier>
        {
            return bus.Dispatch(DomainEvent.Created<TIdentifier, TEntity>(userContext, entities), cancellation);
        }

        public Task PublishRemovedEvent<TIdentifier, TEntity>(UserContext userContext, IReadOnlyCollection<TEntity> entities, CancellationToken cancellation)
        where TEntity : IEntity<TIdentifier>
        {
            return bus.Dispatch(DomainEvent.Removed<TIdentifier, TEntity>(userContext, entities), cancellation);
        }

        public Task PublishUpdatedEvent<TIdentifier, TEntity>(UserContext userContext, TEntity current, TEntity previous, CancellationToken cancellation)
        where TEntity : IEntity<TIdentifier>
        {
            return bus.Dispatch(DomainEvent.Updated<TIdentifier, TEntity>(userContext, current, previous), cancellation);
        }

        public Task PublishUpdatedEvent<TIdentifier, TEntity>(UserContext userContext, IReadOnlyCollection<UpdateResult<TEntity>> updates, CancellationToken cancellation)
        where TEntity : IEntity<TIdentifier>
        {
            return bus.Dispatch(DomainEvent.Updated<TIdentifier, TEntity>(userContext, updates), cancellation);
        }

        public Task PublishClientRemovedEvent<TIdentifier, TEntity>(UserContext userContext, IReadOnlyCollection<TIdentifier> identifiers, CancellationToken cancellation)
        where TEntity : IEntity<TIdentifier>
        {
            return bus.Dispatch(ClientDomainEvents.Removed<TIdentifier, TEntity>(userContext, identifiers), cancellation);
        }
    }
}
