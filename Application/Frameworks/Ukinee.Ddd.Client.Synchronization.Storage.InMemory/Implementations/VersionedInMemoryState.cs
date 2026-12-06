using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Exceptions;
using Ukinee.Ddd.Common.Synchronization.Domain;
using Ukinee.Ddd.Common.Versioning.Contracts;

namespace Ukinee.Ddd.Client.Synchronization.Storage.InMemory.Implementations;

public sealed class VersionedInMemoryState<TIdentifier, TEntity>
where TIdentifier : struct, IEquatable<TIdentifier>
where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
{
    private readonly ReaderWriterLockSlim _lock = new ReaderWriterLockSlim(LockRecursionPolicy.NoRecursion);

    private readonly Dictionary<TIdentifier, TEntity> _entities = [];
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

    public readonly struct Snapshot(VersionedInMemoryState<TIdentifier, TEntity> owner)
    {
        public SyncCursor Cursor { get => owner._cursor; set => owner._cursor = value; }
        public IReadOnlyDictionary<TIdentifier, TEntity> Entities => owner._entities;

        public void UpsertVersioned(TEntity entity)
        {
            if (owner._entities.TryGetValue(entity.Identifier, out var existingEntity) && existingEntity.GlobalVersion >= entity.GlobalVersion)
                return;

            owner._entities[entity.Identifier] = entity;
        }

        public void DeleteVersioned(TIdentifier identifier, long version)
        {
            if (owner._entities.TryGetValue(identifier, out var existing) && existing.GlobalVersion >= version)
                return;

            owner._entities.Remove(identifier);
        }

        public TEntity? FindByIdCore(TIdentifier identifier, Func<TEntity, bool> filter)
        {
            if (owner._entities.TryGetValue(identifier, out var entity) == false || filter.Invoke(entity) == false)
                return null;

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
