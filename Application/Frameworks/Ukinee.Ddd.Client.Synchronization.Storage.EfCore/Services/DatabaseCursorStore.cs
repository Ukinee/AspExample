using Microsoft.EntityFrameworkCore;
using Ukinee.Ddd.Client.Synchronization.Contracts;
using Ukinee.Ddd.Client.Synchronization.Storage.EfCore.Features;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Storage.EfCore.Context;
using Ukinee.Ddd.Common.Synchronization.Domain;
using Ukinee.Ddd.Common.Versioning.Contracts;

namespace Ukinee.Ddd.Client.Synchronization.Storage.EfCore.Services;

public class DatabaseCursorStore<TTag, TIdentifier, TEntity>(TaggedDbContext<TTag> context) : ICursorStore<TEntity>
where TIdentifier : struct, IEquatable<TIdentifier>
where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
{
    public async ValueTask<SyncCursor> GetAsync(CancellationToken cancellationToken)
    {
        var existing = await Get(cancellationToken);

        return new SyncCursor(existing.GlobalVersion, existing.EntityCursor, existing.TombstoneCursor);
    }

    public async ValueTask SetAsync(SyncCursor cursor, CancellationToken cancellationToken)
    {
        var existing = await Get(cancellationToken);

        existing.EntityCursor = cursor.EntityCursor;
        existing.GlobalVersion = cursor.GlobalVersion;
        existing.TombstoneCursor = cursor.TombstoneCursor;
        
        context.Update(existing);
        
        await context.SaveChangesAsync(cancellationToken);
    }

    public async ValueTask ResetAsync(CancellationToken cancellationToken)
    {
        await SetAsync(SyncCursor.Empty, cancellationToken);
    }

    private async ValueTask<CursorEntry> Get(CancellationToken cancellationToken)
    {
        var key = CursorEntryUtils<TTag, TEntity>.Key;

        var existing = await context.Set<CursorEntry>().FirstOrDefaultAsync(x => x.Key == key, cancellationToken);

        if (existing == null)
            throw new KeyNotFoundException(
                $"The key {key} was not found. {nameof(EntityCursorFeature<TTag, TIdentifier, TEntity>)} must be registered with {nameof(DatabaseCursorStore<TTag, TIdentifier, TEntity>)}"
            );

        return existing;
    }
}
