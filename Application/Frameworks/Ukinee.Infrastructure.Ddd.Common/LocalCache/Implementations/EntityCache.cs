using System.Collections.Concurrent;
using Microsoft.Extensions.Options;
using Ukinee.Infrastructure.Ddd.Common.Entities;
using Ukinee.Infrastructure.Ddd.Common.LocalCache.Contracts;
using Ukinee.Infrastructure.Ddd.Common.LocalCache.Options;

namespace Ukinee.Infrastructure.Ddd.Common.LocalCache.Implementations;

public sealed class EntityCache<TIdentifier, TEntity>(IOptions<CachingOptions> options, TimeProvider timeProvider)
    : IEntityCache<TIdentifier, TEntity>
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct
{
    private readonly record struct Entry(TEntity? Entity, DateTimeOffset ExpiresAt);

    private readonly ConcurrentDictionary<TIdentifier, Entry> _entries = new ConcurrentDictionary<TIdentifier, Entry>();

    public long LastKnownVersion => throw new NotSupportedException();

    public CacheLookupResult<TEntity> Lookup(TIdentifier id)
    {
        if (!_entries.TryGetValue(id, out var entry))
            return new CacheLookupResult<TEntity>(CacheLookupStatus.Unknown, null);

        if (entry.ExpiresAt <= timeProvider.GetUtcNow())
        {
            _entries.TryRemove(new KeyValuePair<TIdentifier, Entry>(id, entry));

            return new CacheLookupResult<TEntity>(CacheLookupStatus.Unknown, null);
        }

        return entry.Entity is not null
            ? new CacheLookupResult<TEntity>(CacheLookupStatus.Hit, entry.Entity)
            : new CacheLookupResult<TEntity>(CacheLookupStatus.KnownMissing, null);
    }

    public void Upsert(TEntity entity)
    {
        var expiresAt = GetExpiration();
        _entries[entity.Identifier] = new Entry(entity, expiresAt);
    }

    public void Upsert(IEnumerable<TEntity> entities)
    {
        var expiresAt = GetExpiration();

        foreach (var entity in entities)
        {
            _entries[entity.Identifier] = new Entry(entity, expiresAt);
        }
    }

    public void MarkNotExists(TIdentifier id)
    {
        _entries[id] = new Entry(null, GetExpiration());
    }

    public void MarkNotExists(IEnumerable<TIdentifier> ids)
    {
        var expiresAt = GetExpiration();

        foreach (var id in ids)
            _entries[id] = new Entry(null, expiresAt);
    }

    public void Invalidate(IEnumerable<TIdentifier> ids)
    {
        foreach (var id in ids)
            _entries.TryRemove(id, out _);
    }

    public void Invalidate(TIdentifier id)
    {
        _entries.TryRemove(id, out _);
    }

    public void CleanupExpired()
    {
        var now = timeProvider.GetUtcNow();

        foreach (var pair in _entries)
            if (pair.Value.ExpiresAt <= now)
                _entries.TryRemove(pair);
    }

    public void Clear()
    {
        _entries.Clear();
    }

    public void UpdateVersion(long version)
    {
        throw new NotSupportedException();
    }

    private DateTimeOffset GetExpiration() =>
        timeProvider.GetUtcNow() + options.Value.CacheDuration;
}
