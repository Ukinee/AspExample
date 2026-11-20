using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Extensions.Versioning.Domain;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Extensions.Versioning.Contracts;

public interface ISyncDataReader<TIdentifier, TEntity>
where TEntity : class, IEntityWithVersion<TEntity>, IEntity<TIdentifier>
where TIdentifier : notnull
{
    public Task<SyncResponse<TIdentifier, TEntity>> ReadPage(
        UserContext userContext,
        SyncCursor cursor,
        int maxEntries,
        CancellationToken cancellationToken
    );
}
