using Ukinee.Infrastructure.Ddd.Common.Entities;
using Ukinee.Infrastructure.Ddd.Common.EntityFeatures.Contracts;

namespace Ukinee.Infrastructure.Ddd.Common.LocalCache.Contracts;

public enum CacheLookupStatus
{
    Unknown,
    Hit,
    KnownMissing,
}

public readonly record struct CacheLookupResult<TEntity>(CacheLookupStatus Status, TEntity? Entity)
where TEntity : class
{
    public bool IsHit => Status == CacheLookupStatus.Hit;
    public bool IsKnownMissing => Status == CacheLookupStatus.KnownMissing;
    public bool IsUnknown => Status == CacheLookupStatus.Unknown;
}

public interface IEntityCache<in TIdentifier, TEntity>
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct
{
    CacheLookupResult<TEntity> Lookup(TIdentifier id);

    void Upsert(TEntity entity);
    void Upsert(IEnumerable<TEntity> entities);

    void MarkNotExists(TIdentifier id);
    void MarkNotExists(IEnumerable<TIdentifier> ids);

    void Invalidate(TIdentifier id);
    void Invalidate(IEnumerable<TIdentifier> ids);

    void CleanupExpired();
    void Clear();
}

public interface IVersionedEntityCache<TIdentifier, TEntity> : IEntityCache<TIdentifier, TEntity>
where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
where TIdentifier : struct
{
    SyncCursor LastKnownCursor { get; }
    void UpdateCursor(SyncCursor version);

    void MarkNotExists(DeletedEntry<TIdentifier> id);
    void MarkNotExists(IEnumerable<DeletedEntry<TIdentifier>> ids);
}
