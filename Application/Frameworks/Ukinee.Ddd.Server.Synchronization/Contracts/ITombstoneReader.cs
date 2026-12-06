using System.Linq.Expressions;
using Ardalis.Specification;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Synchronization.Domain;
using Ukinee.Ddd.Common.Versioning.Contracts;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Server.Synchronization.Contracts;

public interface ITombstoneReader<TIdentifier, TEntity>
where TEntity : class, IEntityWithVersion<TEntity>, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
{
    public IAsyncEnumerable<Tombstone<TIdentifier, TEntity>> FindManyAsync(
        UserContext userContext,
        Specification<Tombstone<TIdentifier, TEntity>> specification,
        CancellationToken cancellationToken
    );
}

public interface ITombstoneRepository<TIdentifier, TEntity>
where TEntity : class, IEntityWithVersion<TEntity>, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
{
    public IAsyncEnumerable<Tombstone<TIdentifier, TEntity>> FindManyAsync(
        Specification<Tombstone<TIdentifier, TEntity>> specification,
        Expression<Func<Tombstone<TIdentifier, TEntity>, bool>> filter,
        CancellationToken cancellationToken
    );
}

// public enum LookupStatus
// {
//     Unknown,
//     Hit,
//     KnownMissing,
// }
//
// public readonly record struct LookupResult<TEntity>(LookupStatus Status, TEntity? Entity)
// where TEntity : class
// {
//     public bool IsHit => Status == LookupStatus.Hit;
//     public bool IsKnownMissing => Status == LookupStatus.KnownMissing;
//     public bool IsUnknown => Status == LookupStatus.Unknown;
// }
//
// public interface ITombstoneStore<TIdentifier, TEntity>
// where TEntity : class, IEntityWithVersion<TEntity>, IEntity<TIdentifier>
// where TIdentifier : struct, IEquatable<TIdentifier>
// {
//     
// }