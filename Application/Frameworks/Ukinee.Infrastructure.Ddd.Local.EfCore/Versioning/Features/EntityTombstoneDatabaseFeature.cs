using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Ukinee.Infrastructure.Ddd.Common.Entities;
using Ukinee.Infrastructure.Ddd.Common.EntityFeatures.Contracts;
using Ukinee.Infrastructure.Ddd.Local.EfCore.Core;
using Ukinee.Infrastructure.Ddd.Local.EfCore.Versioning.Contracts;
using Ukinee.Infrastructure.Ddd.Local.EfCore.Versioning.Domain;
using Ukinee.Infrastructure.Ddd.Local.Tombstones;

namespace Ukinee.Infrastructure.Ddd.Local.EfCore.Versioning.Features;

public class EntityTombstoneDatabaseFeature<TTag, TIdentifier, TEntity>(TimeProvider timeProvider) :
    IEntityVersionSaveChangesInterceptor<TTag>,
    IEntityDatabaseFeature<TTag>
where TEntity : class, IEntityWithVersion<TEntity>, IEntity<TIdentifier>
{
    public ValueTask Handle(long nextVersion, DbContext context, DbContextEventData eventData, CancellationToken cancellationToken)
    {
        var changedEntries = context
            .ChangeTracker
            .Entries<TEntity>()
            .Where(e => e.State is EntityState.Deleted);

        var now = timeProvider.GetUtcNow();

        var tombstoneSet = context.Set<Tombstone<TIdentifier, TEntity>>();
        var cursor = 1;
        
        foreach (var entry in changedEntries)
        {
            var tombstone = new Tombstone<TIdentifier, TEntity> {
                Identifier = Guid.NewGuid(),
                EntityIdentifier = entry.Entity.Identifier,
                GlobalVersion = nextVersion,
                DeletedAt = now,
                Cursor = cursor,
            };

            cursor++;

            tombstoneSet.Add(tombstone);
        }

        return ValueTask.CompletedTask;
    }

    public void Register(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tombstone<TIdentifier, TEntity>>(b =>
            {
                b.HasKey(e => e.Identifier);
                b.ToTable(Tombstone<TIdentifier, TEntity>.TableName);
            }
        );
    }
}
