using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using Ardalis.Specification;
using Ardalis.Specification.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Extensions.Versioning.Contracts;
using Ukinee.Ddd.Extensions.Versioning.Domain;
using Ukinee.Ddd.Extensions.Versioning.Local.Contracts;
using Ukinee.Ddd.Local.EfCore.Context;

namespace Ukinee.Ddd.Extensions.Versioning.EfCore.Services;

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
