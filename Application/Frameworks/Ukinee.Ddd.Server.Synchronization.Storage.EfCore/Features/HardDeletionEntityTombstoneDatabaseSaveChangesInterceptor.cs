using Microsoft.EntityFrameworkCore;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Storage.Contracts;
using Ukinee.Ddd.Common.Versioning.Contracts;
using Ukinee.Ddd.Server.Synchronization.Storage.EfCore.Contracts;

namespace Ukinee.Ddd.Server.Synchronization.Storage.EfCore.Features;

public class HardDeletionEntityTombstoneDatabaseSaveChangesInterceptor<TTag, TIdentifier, TEntity>(
    IEntityAccessTagger<TIdentifier, TEntity> entityAccessTagger,
    TimeProvider timeProvider
) : TombstoneCreatorInterceptorBase<TTag, TIdentifier, TEntity>(entityAccessTagger, timeProvider),
    IEntityVersionSaveChangesInterceptor<TTag>
where TEntity : class, IEntityWithVersion<TEntity>, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
{
    public ValueTask Handle(long nextVersion, DbContext context, CursorCounter cursorCounter, CancellationToken cancellationToken)
    {
        var changedEntries = context
            .ChangeTracker
            .Entries<TEntity>()
            .Where(e => e.State is EntityState.Deleted);

        CreateTombstones(nextVersion, context, cursorCounter, changedEntries);

        return ValueTask.CompletedTask;
    }
}
