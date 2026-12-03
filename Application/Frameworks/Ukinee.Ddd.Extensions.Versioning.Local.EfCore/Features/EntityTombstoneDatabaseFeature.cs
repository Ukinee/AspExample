using System.Collections.Immutable;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Ukinee.DbAccess.Extensions;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.EntityFeatures.Contracts;
using Ukinee.Ddd.Extensions.Versioning.Contracts;
using Ukinee.Ddd.Extensions.Versioning.Domain;
using Ukinee.Ddd.Extensions.Versioning.EfCore.Contracts;
using Ukinee.Ddd.Extensions.Versioning.EfCore.Domain;
using Ukinee.Ddd.Local.Contracts;
using Ukinee.Ddd.Local.EfCore.Contracts;
using Ukinee.Ddd.Local.Tombstones;

namespace Ukinee.Ddd.Extensions.Versioning.EfCore.Features;

public class EntityTombstoneDatabaseFeature<TTag, TIdentifier, TEntity>(
    IEntityAccessTagger<TIdentifier, TEntity> entityAccessTagger,
    TimeProvider timeProvider
) : IEntityVersionSaveChangesInterceptor<TTag>,
    IDatabaseFeature<TTag>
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

        var prefix = AccessTagPrefix<TTag, TEntity>.Feature("Tombstone");

        foreach (var entry in changedEntries)
        {
            var tags = entityAccessTagger.GetTags(entry.Entity).Select(tag => tag.ToGroupKey(prefix)).ToImmutableArray();

            var tombstone = new Tombstone<TIdentifier, TEntity> {
                Identifier = Guid.NewGuid(),
                EntityIdentifier = entry.Entity.Identifier,
                GlobalVersion = nextVersion,
                DeletedAt = now,
                Cursor = cursor,
                Reason = TombstoneReason.Deleted,
                RevokedTags = null,
                AccessTags = tags,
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
                b.ToTable(Tombstone<TIdentifier, TEntity>.TableName);
                
                b.HasKey(e => e.Identifier);

                b.OwnsMany(
                    t => t.Tags,
                    tagsBuilder =>
                    {
                        tagsBuilder.ToTable($"{Tombstone<TIdentifier, TEntity>.TableName}.Tags");
                        tagsBuilder.WithOwner().HasForeignKey("TombstoneIdentifier");
                        tagsBuilder.HasKey("TombstoneIdentifier", nameof(TombstoneTag.Kind), nameof(TombstoneTag.TagKey));
                        tagsBuilder.HasIndex(x => x.TagKey);
                    }
                );
            }
        );
    }
}

public class AccessRevocationEntityTombstoneDatabaseFeature<TTag, TIdentifier, TEntity>(
    IEntityAccessTagger<TIdentifier, TEntity> entityAccessTagger,
    TimeProvider timeProvider
) : IEntityVersionSaveChangesInterceptor<TTag>
where TEntity : class, IEntityWithVersion<TEntity>, IEntity<TIdentifier>
where TIdentifier : struct
{
    public async ValueTask Handle(
        long nextVersion,
        DbContext context,
        DbContextEventData eventData,
        CancellationToken ct
    )
    {
        var modified = context
            .ChangeTracker
            .Entries<TEntity>()
            .Where(e => e.State == EntityState.Modified)
            .ToList();

        if (modified.Count == 0)
            return;

        var ids = modified.Select(e => e.Entity.Identifier).ToList();

        var oldEntities = await context
            .Set<TEntity>()
            .AsNoTracking()
            .WhereIdIn(ids)
            .ToListAsync(ct);

        var oldById = oldEntities.ToDictionary(e => e.Identifier);

        var tombstoneSet = context.Set<Tombstone<TIdentifier, TEntity>>();
        var cursor = 1;

        var prefix = AccessTagPrefix<TTag, TEntity>.Feature(TombstoneTag.FeatureName);

        foreach (var entry in modified)
        {
            if (!oldById.TryGetValue(entry.Entity.Identifier, out var oldEntity))
                continue;

            var oldTags = entityAccessTagger.GetTags(oldEntity).Select(tag => tag.ToGroupKey(prefix)).Order().ToList();
            var newTags = entityAccessTagger.GetTags(entry.Entity).Select(tag => tag.ToGroupKey(prefix)).Order().ToList();

            if (oldTags.SequenceEqual(newTags))
                continue;

            var removed = oldTags.Except(newTags).ToImmutableArray();

            if (removed.Length == 0)
                continue;

            tombstoneSet.Add(
                new Tombstone<TIdentifier, TEntity> {
                    Identifier = Guid.NewGuid(),
                    EntityIdentifier = entry.Entity.Identifier,
                    GlobalVersion = nextVersion,
                    Cursor = cursor++,
                    DeletedAt = timeProvider.GetUtcNow(),
                    Reason = TombstoneReason.AccessRevoked,
                    RevokedTags = removed,
                    AccessTags = null,
                }
            );
        }
    }
}
