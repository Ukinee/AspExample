using System.Collections.Concurrent;
using Ardalis.Specification;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.EntityFeatures.Contracts;
using Ukinee.Ddd.Common.Exceptions;
using Ukinee.Ddd.Extensions.Versioning.Contracts;
using Ukinee.Ddd.Local.Tombstones;

namespace Ukinee.Ddd.Extensions.Versioning.InMemory.Transacted;

public class InMemoryStore<TIdentifier, TEntity>
where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
where TIdentifier : notnull
{
    public async Task WriteAsync(Action<Session> action, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public class Session
    {
        
    }
}