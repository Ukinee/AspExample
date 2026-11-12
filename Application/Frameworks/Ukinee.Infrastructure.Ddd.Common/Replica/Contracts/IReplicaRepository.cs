using Ukinee.Infrastructure.Ddd.Common.Entities;
using Ukinee.Infrastructure.Ddd.Common.EntityFeatures.Contracts;

namespace Ukinee.Infrastructure.Ddd.Common.Replica.Contracts;

public enum LookupStatus
{
    Unknown,
    Hit,
    KnownMissing,
}

public readonly record struct LookupResult<TEntity>(LookupStatus Status, TEntity? Entity)
where TEntity : class
{
    public bool IsHit => Status == LookupStatus.Hit;
    public bool IsKnownMissing => Status == LookupStatus.KnownMissing;
    public bool IsUnknown => Status == LookupStatus.Unknown;
}

public interface IReplicaRepository<TIdentifier, TEntity>
where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
where TIdentifier : struct
{
    public ValueTask<SyncCursor> GetLastKnownCursor();

    public ValueTask UpdateCursor(SyncCursor cursor);

    public ValueTask<LookupResult<TEntity>> Lookup(TIdentifier identifier);

    public ValueTask Upsert(IEnumerable<TEntity> entities);
    public ValueTask MarkNotExists(IEnumerable<UpdatedVersionedEntry<TIdentifier>> entries);
    public ValueTask MarkNotExists(IEnumerable<TIdentifier> entries);
    public ValueTask Clear();
}

public static class SyncedRepositoryExtensions
{
    extension<TIdentifier, TEntity>(IReplicaRepository<TIdentifier, TEntity> repository)
    where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
    where TIdentifier : struct
    {
        public ValueTask Upsert(TEntity entity)
        {
            return repository.Upsert([entity]);
        }

        public ValueTask MarkNotExists(TIdentifier identifier)
        {
            return repository.MarkNotExists([identifier]);
        }
    }
}
