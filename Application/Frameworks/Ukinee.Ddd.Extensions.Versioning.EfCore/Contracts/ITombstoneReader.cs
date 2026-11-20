using Ardalis.Specification;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.EntityFeatures.Contracts;
using Ukinee.Ddd.Extensions.Versioning.Contracts;
using Ukinee.Ddd.Extensions.Versioning.Domain;
using Ukinee.Ddd.Extensions.Versioning.EfCore.Domain;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Extensions.Versioning.EfCore.Contracts;

public interface ITombstoneReader<TIdentifier, TEntity>
where TEntity : class, IEntityWithVersion<TEntity>, IEntity<TIdentifier>
where TIdentifier : notnull
{
    public IAsyncEnumerable<Tombstone<TIdentifier, TEntity>> FindManyAsync(
        UserContext userContext,
        Specification<Tombstone<TIdentifier, TEntity>> specification,
        CancellationToken cancellationToken
    );
}
