using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Extensions.Versioning.Contracts;
using Ukinee.Ddd.Extensions.Versioning.Domain;
using Ukinee.Ddd.Extensions.Versioning.Local.Contracts;

namespace Ukinee.Ddd.Extensions.Versioning.Local.InMemory.Implementations;

public class VersionedInMemoryCursorStore<TIdentifier, TEntity, TTombstone>(VersionedInMemoryState<TIdentifier, TEntity, TTombstone> state) :
    ICursorStore<TEntity>
where TIdentifier : struct, IEquatable<TIdentifier>
where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
where TTombstone : ITombstone<TIdentifier, TEntity>
{
    public ValueTask<SyncCursor> GetAsync(CancellationToken cancellationToken)
    {
        return ValueTask.FromResult(state.Read(s => s.Cursor));
    }

    public ValueTask SetAsync(SyncCursor cursor, CancellationToken cancellationToken)
    {
        state.Write(s => s.Cursor = cursor);

        return ValueTask.CompletedTask;
    }

    public ValueTask ResetAsync(CancellationToken cancellationToken)
    {
        return SetAsync(SyncCursor.Empty, cancellationToken);
    }
}
