using System.Linq.Expressions;
using Ardalis.Specification;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Extensions.Versioning.Contracts;
using Ukinee.Ddd.Extensions.Versioning.Domain;
using Ukinee.Ddd.Extensions.Versioning.Local.Contracts;

namespace Ukinee.Ddd.Extensions.Versioning.Local.InMemory.Implementations;

public class VersionedInMemoryTombstoneRepository<TIdentifier, TEntity>(VersionedInMemoryState<TIdentifier, TEntity, Tombstone<TIdentifier, TEntity>> state) :
    ITombstoneRepository<TIdentifier, TEntity>
where TIdentifier : struct, IEquatable<TIdentifier>
where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
{
    public IAsyncEnumerable<Tombstone<TIdentifier, TEntity>> FindManyAsync(
        Specification<Tombstone<TIdentifier, TEntity>> specification,
        Expression<Func<Tombstone<TIdentifier, TEntity>, bool>> filter,
        CancellationToken cancellationToken
    )
    {
        var compiledFilter = filter.Compile();

        return state
            .Read(s =>
                {
                    var filtered = s.Enumerate(s.Tombstones, compiledFilter);

                    return specification.Evaluate(filtered).ToList();
                }
            )
            .ToAsyncEnumerable();
    }
}
