using MediatR;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Extensions.Versioning.Contracts;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Extensions.Versioning.EventBuses;

public static class EventBusExtensions
{
    extension(IPublisher bus)
    {
        public Task PublishClientRemovedEvent<TIdentifier, TEntity>(
            UserContext userContext,
            IReadOnlyCollection<UpdatedVersionedEntry<TIdentifier>> identifiers,
            CancellationToken cancellation
        )
        where TEntity : IEntity<TIdentifier>, IEntityWithVersion<TEntity>
        {
            return bus.Publish(VersionedClientDomainEvents.Removed<TIdentifier, TEntity>(userContext, identifiers), cancellation);
        }
    }
}
