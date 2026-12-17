using Microsoft.EntityFrameworkCore;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.EntityFeatures;
using Ukinee.Ddd.Common.Storage.Contracts;
using Ukinee.Ddd.Common.Versioning.Contracts;
using Ukinee.Ddd.Server.Synchronization.Storage.EfCore.Contracts;

namespace Ukinee.Ddd.Server.Synchronization.Storage.EfCore.Features;

public class SoftDeletionEntityTombstoneDatabaseSaveChangesInterceptor<TTag, TIdentifier, TEntity>(
    IEntityAccessTagger<TIdentifier, TEntity> entityAccessTagger,
    TimeProvider timeProvider
) : TombstoneCreatorInterceptorBase<TTag, TIdentifier, TEntity>(entityAccessTagger, timeProvider),
    IEntityVersionSaveChangesInterceptor<TTag>
where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>, IEntityWithSoftDelete<TEntity>
where TIdentifier : struct, IEquatable<TIdentifier>
{
    public ValueTask Handle(long nextVersion, DbContext context, CursorCounter cursorCounter, CancellationToken cancellationToken)
    {
        var hasDeleted = context
            .ChangeTracker
            .Entries<TEntity>()
            .Any(e => e.State is EntityState.Deleted);

        if (hasDeleted)
            throw new InvalidOperationException("Soft deletion entities doe not support hard deletion"); // todo: to custom exception

        var changedEntries = context
            .ChangeTracker
            .Entries<TEntity>()
            .Where(e => e.State is EntityState.Modified)
            .Where(e => e.Entity.IsDeleted)
            .Where(e => !e.OriginalValues.GetValue<bool>(nameof(IEntityWithSoftDelete<>.IsDeleted)));

        CreateTombstones(nextVersion, context, cursorCounter, changedEntries);

        return ValueTask.CompletedTask;
    }
}
