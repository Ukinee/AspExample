using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Extensions.Replication.Contracts;
using Ukinee.Ddd.Extensions.Versioning.Contracts;

namespace Ukinee.Ddd.Extensions.Replication.InMemory;

public class InMemoryReplicaRepository<TIdentifier, TEntity> : IReplicaRepository<TIdentifier, TEntity>
where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
where TIdentifier : struct
{
    public ValueTask<SyncCursor> GetLastKnownCursor()
    {
        throw new NotImplementedException();
    }
    public ValueTask UpdateCursor(SyncCursor cursor)
    {
        throw new NotImplementedException();
    }
    public ValueTask<LookupResult<TEntity>> Lookup(TIdentifier identifier)
    {
        throw new NotImplementedException();
    }
    public ValueTask Upsert(IEnumerable<TEntity> entities)
    {
        throw new NotImplementedException();
    }
    public ValueTask MarkNotExists(IEnumerable<UpdatedVersionedEntry<TIdentifier>> entries)
    {
        throw new NotImplementedException();
    }
    public ValueTask MarkNotExists(IEnumerable<TIdentifier> entries)
    {
        throw new NotImplementedException();
    }
    public ValueTask Clear()
    {
        throw new NotImplementedException();
    }
}
