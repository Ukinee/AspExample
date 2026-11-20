using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.EntityFeatures.Contracts;
using Ukinee.Users;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Common.EventBuses.Events;

public record DeletedClientDomainEvent<TIdentifier, TEntity> : DomainEvent<TIdentifier, TEntity>
where TEntity : IEntity<TIdentifier>
{
    public required IReadOnlyCollection<TIdentifier> DeletedIdentifiers { get; init; }
}

public class ClientDomainEvents
{
    public static DeletedClientDomainEvent<TIdentifier, TEntity> Removed<TIdentifier, TEntity>(UserContext context, IReadOnlyCollection<TIdentifier> identifiers)
    where TEntity : IEntity<TIdentifier> =>
        new DeletedClientDomainEvent<TIdentifier, TEntity> {
            UserContext = context,
            OccurredAt = DateTimeOffset.UtcNow,
            DeletedIdentifiers = identifiers,
        };
}
