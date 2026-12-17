using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Storage.EfCore.Contracts;
using Ukinee.Ddd.Common.Versioning.Contracts;
using Ukinee.Ddd.Server.Synchronization.Storage.EfCore.Contracts;

namespace Ukinee.Ddd.Server.Synchronization.Storage.EfCore.Features;

public class EntityVersionDatabaseFeature<TTag, TIdentifier, TEntity> :
    IEntityVersionSaveChangesInterceptor<TTag>,
    IDatabaseFeature<TTag>
where TEntity : class, IEntityWithVersion<TEntity>, IEntity<TIdentifier>
{
    public ValueTask Handle(long nextVersion, DbContext context, CursorCounter cursorCounter, CancellationToken cancellationToken)
    {
        var changedEntries = context
            .ChangeTracker
            .Entries<TEntity>()
            .Where(e => e.State is EntityState.Added or EntityState.Modified);

        ref var cursor = ref cursorCounter.Get<TEntity>();

        foreach (var entry in changedEntries)
        {
            entry.Property(e => e.GlobalVersion).CurrentValue = nextVersion;
            entry.Property(e => e.Cursor).CurrentValue = cursor;

            cursor++;
        }

        return ValueTask.CompletedTask;
    }

    public void Register(ModelBuilder modelBuilder)
    {
        var builder = modelBuilder.Entity<TEntity>();

        builder.Property(x => x.GlobalVersion).IsConcurrencyToken();
    }
}
