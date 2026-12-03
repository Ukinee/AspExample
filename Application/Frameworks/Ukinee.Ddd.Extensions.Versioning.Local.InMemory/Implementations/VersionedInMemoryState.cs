using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Exceptions;
using Ukinee.Ddd.Extensions.Versioning.Contracts;
using Ukinee.Ddd.Extensions.Versioning.Domain;

namespace Ukinee.Ddd.Extensions.Versioning.Local.InMemory.Implementations;

public sealed class VersionedInMemoryState<TIdentifier, TEntity, TTombstone>
where TIdentifier : struct, IEquatable<TIdentifier>
where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
where TTombstone : ITombstone<TIdentifier, TEntity>
{
    private readonly ReaderWriterLockSlim _lock = new ReaderWriterLockSlim(LockRecursionPolicy.NoRecursion);

    private readonly Dictionary<TIdentifier, TEntity> _entities = [];
    private readonly Dictionary<TIdentifier, TTombstone> _tombstones = [];
    private SyncCursor _cursor = SyncCursor.Empty;

    public T Read<T>(Func<Snapshot, T> read)
    {
        _lock.EnterReadLock();

        try
        {
            return read(new Snapshot(this));
        }
        finally
        {
            _lock.ExitReadLock();
        }
    }

    public T Write<T>(Func<Snapshot, T> write)
    {
        _lock.EnterWriteLock();

        try
        {
            return write(new Snapshot(this));
        }
        finally
        {
            _lock.ExitWriteLock();
        }
    }

    public void Write(Action<Snapshot> write)
    {
        _lock.EnterWriteLock();

        try
        {
            write(new Snapshot(this));
        }
        finally
        {
            _lock.ExitWriteLock();
        }
    }

    public readonly struct Snapshot(VersionedInMemoryState<TIdentifier, TEntity, TTombstone> owner)
    {
        public SyncCursor Cursor { get => owner._cursor; set => owner._cursor = value; }
        public IReadOnlyDictionary<TIdentifier, TEntity> Entities => owner._entities;
        public IReadOnlyDictionary<TIdentifier, TTombstone> Tombstones => owner._tombstones;

        public void AddVersioned(TEntity entity)
        {
            if (owner._tombstones.TryGetValue(entity.Identifier, out var existingTombstone) && existingTombstone.GlobalVersion >= entity.GlobalVersion)
                return;

            if (owner._entities.TryAdd(entity.Identifier, entity) == false)
                throw new EntityAlreadyExistsException<TIdentifier, TEntity>(entity.Identifier);

            owner._tombstones.Remove(entity.Identifier);
        }

        public void UpsertVersioned(TEntity entity)
        {
            if (owner._entities.TryGetValue(entity.Identifier, out var existingEntity) && existingEntity.GlobalVersion >= entity.GlobalVersion)
                return;

            if (owner._tombstones.TryGetValue(entity.Identifier, out var existingTombstone) && existingTombstone.GlobalVersion >= entity.GlobalVersion)
                return;

            owner._entities[entity.Identifier] = entity;
            owner._tombstones.Remove(entity.Identifier);
        }

        public void DeleteVersioned(TTombstone deleted)
        {
            if (owner._entities.TryGetValue(deleted.EntityIdentifier, out var existing) && existing.GlobalVersion >= deleted.GlobalVersion)
                return;

            owner._entities.Remove(deleted.EntityIdentifier);
            owner._tombstones[deleted.EntityIdentifier] = deleted;
        }

        public TEntity? FindByIdCore(TIdentifier identifier, Func<TEntity, bool> filter)
        {
            if (owner._entities.TryGetValue(identifier, out var entity) == false || filter.Invoke(entity) == false)
                return default;

            return entity;
        }

        public TEntity GetByIdCore(TIdentifier identifier, Func<TEntity, bool> filter)
        {
            var exiting = FindByIdCore(identifier, filter);

            return exiting ?? throw new EntityNotFoundException<TIdentifier, TEntity>(identifier);
        }

        public IEnumerable<TItem> Enumerate<TItem>(IReadOnlyDictionary<TIdentifier, TItem> itemsMap, Func<TItem, bool> filter)
        {
            foreach ((_, var item) in itemsMap)
            {
                if (filter.Invoke(item))
                {
                    yield return item;
                }
            }
        }
    }
}
