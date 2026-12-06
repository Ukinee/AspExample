using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using Ardalis.Specification;
using Ardalis.Specification.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Storage.EfCore.Context;
using Ukinee.Ddd.Common.Synchronization.Domain;
using Ukinee.Ddd.Common.Versioning.Contracts;
using Ukinee.Ddd.Server.Synchronization.Contracts;

namespace Ukinee.Ddd.Server.Synchronization.Storage.EfCore.Services;

public class DatabaseTombstoneRepository<TTag, TIdentifier, TEntity>(TaggedDbContext<TTag> context) : ITombstoneRepository<TIdentifier, TEntity>
where TIdentifier : struct, IEquatable<TIdentifier>
where TEntity : class, IEntityWithVersion<TEntity>, IEntity<TIdentifier>
{
    public async IAsyncEnumerable<Tombstone<TIdentifier, TEntity>> FindManyAsync(
        Specification<Tombstone<TIdentifier, TEntity>> specification,
        Expression<Func<Tombstone<TIdentifier, TEntity>, bool>> filter,
        [EnumeratorCancellation] CancellationToken cancellationToken
    )
    {
        var enumerable = context
            .Set<Tombstone<TIdentifier, TEntity>>()
            .Where(filter)
            .WithSpecification(specification)
            .AsAsyncEnumerable()
            .WithCancellation(cancellationToken);

        await foreach (var entity in enumerable)
        {
            yield return entity;
        }
    }
}
