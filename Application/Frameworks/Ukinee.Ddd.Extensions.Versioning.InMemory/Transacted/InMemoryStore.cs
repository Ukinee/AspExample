using System.Collections.Concurrent;
using Ardalis.Specification;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.EntityFeatures.Contracts;
using Ukinee.Ddd.Common.Exceptions;
using Ukinee.Ddd.Local.Tombstones;

namespace Ukinee.Ddd.Extensions.Versioning.InMemory.Transacted;

public class InMemoryStore<TIdentifier, TEntity>
where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
where TIdentifier : notnull
{
    public readonly record struct StoredEntry(TEntity Entity, long Version, int Cursor);

    public sealed record Tombstone(
        long Version,
        int Cursor,
        TombstoneReason Reason,
        DateTimeOffset At
    );

    public readonly ConcurrentDictionary<TIdentifier, StoredEntry> Collection = new();
    public readonly ConcurrentDictionary<TIdentifier, Tombstone> Tombstones = new();

    private readonly SemaphoreSlim _writeLock = new(1, 1);
    private long _nextVersion;

    /// <summary>Текущая глобальная версия. Используется клиентом как точка старта полного ресинка.</summary>
    public long CurrentVersion => Interlocked.Read(ref _nextVersion);

    /// <summary>Минимальная версия среди оставшихся томбстоунов.
    /// Если клиент отстал сильнее — ему нужен полный ресинк, а не catch-up.</summary>
    public long? OldestTombstoneVersion => Tombstones.IsEmpty ? null : Tombstones.Min(p => p.Value.Version);

    // -------- Read --------

    public TEntity? FindById(TIdentifier identifier, Func<TEntity, bool> predicate)
    {
        return Collection.TryGetValue(identifier, out var e) && predicate(e.Entity)
            ? VersionPolicy<TEntity>.Materialize(e.Entity, e.Version, e.Cursor)
            : null;
    }

    public IAsyncEnumerable<TEntity> FindMany(Specification<TEntity> specification, Func<TEntity, bool> filter)
    {
        var result = specification.Evaluate(ToFilteredValuesNonAlloc());

        return result.ToAsyncEnumerable();

        IEnumerable<TEntity> ToFilteredValuesNonAlloc()
        {
            foreach (var pair in Collection)
            {
                var value = pair.Value;

                if (filter(value.Entity))
                    yield return VersionPolicy<TEntity>.Materialize(value.Entity, value.Version, value.Cursor);
            }
        }
    }

    public bool Exists(TIdentifier identifier) =>
        Collection.ContainsKey(identifier);

    // -------- Sync (catch-up) --------

    /// <summary>Сущности строго после (version, cursor), отсортированные по (version, cursor).</summary>
    public IReadOnlyList<(TIdentifier Id, StoredEntry Entry)> GetEntitiesAfter(long version, int cursor, int limit)
    {
        return Collection
            .Where(p => IsAfter(p.Value.Version, p.Value.Cursor, version, cursor))
            .OrderBy(p => p.Value.Version)
            .ThenBy(p => p.Value.Cursor)
            .Take(limit)
            .Select(p => (p.Key, p.Value))
            .ToList();
    }

    /// <summary>Томбстоуны строго после (version, cursor), отсортированные по (version, cursor).</summary>
    public IReadOnlyList<(TIdentifier Id, Tombstone Tombstone)> GetTombstonesAfter(long version, int cursor, int limit)
    {
        return Tombstones
            .Where(p => IsAfter(p.Value.Version, p.Value.Cursor, version, cursor))
            .OrderBy(p => p.Value.Version)
            .ThenBy(p => p.Value.Cursor)
            .Take(limit)
            .Select(p => (p.Key, p.Value))
            .ToList();
    }

    private static bool IsAfter(long v, int c, long afterV, int afterC) =>
        v > afterV || (v == afterV && c > afterC);

    // -------- Write --------

    public async Task WriteAsync(Action<WriteSession> action, CancellationToken cancellationToken)
    {
        await _writeLock.WaitAsync(cancellationToken);

        try
        {
            var version = ++_nextVersion;
            action(new WriteSession(this, version));
        }
        finally
        {
            _writeLock.Release();
        }
    }

    public async Task<TResult> WriteAsync<TResult>(Func<WriteSession, TResult> action, CancellationToken cancellationToken)
    {
        await _writeLock.WaitAsync(cancellationToken);

        try
        {
            var version = ++_nextVersion;

            return action(new WriteSession(this, version));
        }
        finally
        {
            _writeLock.Release();
        }
    }

    private long GetVersion(TIdentifier identifier)
    {
        if (!Collection.TryGetValue(identifier, out var entry))
            throw new EntityNotFoundException<TIdentifier, TEntity>(identifier);

        return VersionPolicy<TEntity>.GetVersion(entry.Entity);
    }

    // -------- Retention --------

    /// <summary>Удаляет томбстоуны с версией &lt; version. Возвращает количество удалённых.
    /// Инвариант «удалять только в порядке от старых к новым» соблюдается через сортировку
    /// и отсечку по version. После вызова клиент, чей курсор &lt; version, обязан сделать полный ресинк.</summary>
    public async Task<int> PruneTombstonesBeforeAsync(long version, CancellationToken cancellationToken)
    {
        await _writeLock.WaitAsync(cancellationToken);

        try
        {
            var ids = Tombstones
                .Where(p => p.Value.Version < version)
                .OrderBy(p => p.Value.Version)
                .ThenBy(p => p.Value.Cursor)
                .Select(p => p.Key)
                .ToList();

            var removed = 0;

            foreach (var id in ids)
                if (Tombstones.TryRemove(id, out _))
                    removed++;

            return removed;
        }
        finally
        {
            _writeLock.Release();
        }
    }

    // -------- Session --------

    public sealed class WriteSession
    {
        private readonly InMemoryStore<TIdentifier, TEntity> _store;
        private readonly long _version;
        private int _nextCursor;
        private readonly HashSet<TIdentifier> _written = new();

        internal WriteSession(InMemoryStore<TIdentifier, TEntity> store, long version)
        {
            _store = store;
            _version = version;
            _nextCursor = 0;
        }

        public long Version => _version;

        public long GetVersion(TIdentifier identifier) =>
            _store.GetVersion(identifier);

        public void UpsertNew(TEntity entity)
        {
            var identifier = entity.Identifier;
            EnsureNotWritten(identifier);

            if (_store.Collection.ContainsKey(identifier))
                throw new EntityAlreadyExistsException<TIdentifier, TEntity>(identifier);

            var cursor = _nextCursor++;

            _store.Collection[identifier] = new StoredEntry(
                VersionPolicy<TEntity>.Materialize(entity, _version, cursor),
                _version,
                cursor
            );
        }

        public void UpsertIfVersion(TEntity entity, long expectedVersion)
        {
            var identifier = entity.Identifier;
            EnsureNotWritten(identifier);

            var currentVersion = GetVersion(identifier);

            if (currentVersion != expectedVersion)
                throw new ConcurrencyException(identifier, expectedVersion, currentVersion);

            var cursor = _nextCursor++;

            _store.Collection[identifier] = new StoredEntry(
                VersionPolicy<TEntity>.Materialize(entity, _version, cursor),
                _version,
                cursor
            );
        }

        public void RemoveIfVersion(TIdentifier identifier, long expectedVersion)
        {
            EnsureNotWritten(identifier);

            var currentVersion = GetVersion(identifier);

            if (currentVersion != expectedVersion)
                throw new ConcurrencyException(identifier, expectedVersion, currentVersion);

            var cursor = _nextCursor++;
            _store.Collection.Remove(identifier, out _);
            _store.Tombstones[identifier] = new Tombstone(_version, cursor, TombstoneReason.Deleted, DateTimeOffset.UtcNow);
        }

        // --- Для rollback: не проверяют _written, восстанавливают точное состояние ---

        internal void ForceUpsert(TEntity entity, long version, int cursor)
        {
            _store.Collection[entity.Identifier] = new StoredEntry(
                VersionPolicy<TEntity>.Materialize(entity, version, cursor),
                version,
                cursor
            );
        }

        internal void ForceRemove(TIdentifier id)
        {
            _store.Collection.TryRemove(id, out _);
        }

        internal void ForceRestoreTombstone(TIdentifier id, Tombstone tombstone)
        {
            _store.Tombstones[id] = tombstone;
        }

        internal void ForceClearTombstone(TIdentifier id)
        {
            _store.Tombstones.TryRemove(id, out _);
        }

        public bool Exists(TIdentifier identifier) =>
            _store.Collection.ContainsKey(identifier);

        public TEntity? FindById(TIdentifier identifier)
        {
            if (!_store.Collection.TryGetValue(identifier, out var e))
                return null;

            return VersionPolicy<TEntity>.Materialize(e.Entity, e.Version, e.Cursor);
        }

        public StoredEntry? FindEntry(TIdentifier identifier) =>
            _store.Collection.TryGetValue(identifier, out var e) ? e : null;

        public Tombstone? FindTombstone(TIdentifier identifier) =>
            _store.Tombstones.GetValueOrDefault(identifier);

        public long GetExistingVersionOrZero(TIdentifier identifier)
        {
            if (_store.Collection.TryGetValue(identifier, out var e))
                return VersionPolicy<TEntity>.GetVersion(e.Entity);

            return 0;
        }

        private void EnsureNotWritten(TIdentifier identifier)
        {
            // HashSet.Add возвращает false, если элемент уже был — заодно гарантия инварианта
            // «один идентификатор — одна запись на версию».
            if (!_written.Add(identifier))
                throw new InvalidOperationException(
                    $"Entity {identifier} was already written in this write session. " +
                    $"One identifier can be written at most once per version."
                );
        }
    }
}

public class ConcurrencyException : Exception
{
    public long ExpectedVersion { get; }
    public long CurrentVersion { get; }

    public ConcurrencyException(object identifier, long expectedVersion, long currentVersion) : base(
        $"Entity with identifier {identifier} was changed. Expected version {expectedVersion}, current version {currentVersion}"
    )
    {
        ExpectedVersion = expectedVersion;
        CurrentVersion = currentVersion;
    }
}
