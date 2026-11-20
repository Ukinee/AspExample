using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.EventBuses.Events;
using Ukinee.Ddd.Extensions.Versioning.Contracts;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Extensions.Versioning.EventBuses;

public record DeletedVersionedClientDomainEvent<TIdentifier, TEntity> : DomainEvent<TIdentifier, TEntity>
where TEntity : IEntity<TIdentifier>, IEntityWithVersion<TEntity>
{
    public required IReadOnlyCollection<UpdatedVersionedEntry<TIdentifier>> DeletedIdentifiers { get; init; }
}

public class VersionedClientDomainEvents
{
    public static DeletedVersionedClientDomainEvent<TIdentifier, TEntity> Removed<TIdentifier, TEntity>(
        UserContext context,
        IReadOnlyCollection<UpdatedVersionedEntry<TIdentifier>> identifiers
    )
    where TEntity : IEntity<TIdentifier>, IEntityWithVersion<TEntity> =>
        new DeletedVersionedClientDomainEvent<TIdentifier, TEntity> {
            UserContext = context,
            OccurredAt = DateTimeOffset.UtcNow,
            DeletedIdentifiers = identifiers,
        };
}
