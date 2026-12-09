using System.Collections.Immutable;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Ukinee.DbAccess.Extensions;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Storage.Contracts;
using Ukinee.Ddd.Common.Storage.EfCore.Contracts;
using Ukinee.Ddd.Common.Synchronization.Domain;
using Ukinee.Ddd.Common.Versioning.Contracts;
using Ukinee.Ddd.Server.Synchronization.Storage.EfCore.Contracts;

namespace Ukinee.Ddd.Server.Synchronization.Storage.EfCore.Features;

public class EntityTombstoneDatabaseFeature<TTag, TIdentifier, TEntity>(
    IEntityAccessTagger<TIdentifier, TEntity> entityAccessTagger,
    TimeProvider timeProvider
) : IEntityVersionSaveChangesInterceptor<TTag>,
    IDatabaseFeature<TTag>
where TEntity : class, IEntityWithVersion<TEntity>, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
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

        var prefix = AccessTagPrefix<TTag, TEntity>.Feature(TombstoneTag.FeatureName);

        foreach (var entry in changedEntries)
        {
            var tags = entityAccessTagger
                .GetTags(entry.Entity)
                .Select(tag => tag.ToGroupKey(prefix))
                .Select(t => new TombstoneTag(t, TombstoneTagKind.Access))
                .ToList();

            var tombstone = new Tombstone<TIdentifier, TEntity> {
                Identifier = Guid.NewGuid(),
                EntityIdentifier = entry.Entity.Identifier,
                GlobalVersion = nextVersion,
                DeletedAt = now,
                Cursor = cursor,
                Reason = TombstoneReason.Deleted,
                Tags = tags,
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

                b.ComplexProperty(e => e.EntityIdentifier);

                b.OwnsMany(
                    t => t.Tags,
                    tagsBuilder =>
                    {
                        tagsBuilder.ToTable($"{Tombstone<TIdentifier, TEntity>.TableName}.Tags");
                        
                        tagsBuilder.Property<Guid>("TombstoneIdentifier").HasColumnName("TombstoneIdentifier");
                        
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
where TIdentifier : struct, IEquatable<TIdentifier>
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

            var oldKeys = entityAccessTagger.GetTags(oldEntity).Select(tag => tag.ToGroupKey(prefix)).Order().ToList();
            var newKeys = entityAccessTagger.GetTags(entry.Entity).Select(tag => tag.ToGroupKey(prefix)).Order().ToList();

            if (oldKeys.SequenceEqual(newKeys))
                continue;

            var revoked = oldKeys.Except(newKeys).ToImmutableArray();

            if (revoked.Length == 0)
                continue;

            var tags = new List<TombstoneTag>();

            var accessTags = newKeys.Select(t => new TombstoneTag(t, TombstoneTagKind.Access));
            var revokedTags = revoked.Select(t => new TombstoneTag(t, TombstoneTagKind.Revoked));

            tags.AddRange(accessTags);
            tags.AddRange(revokedTags);

            tombstoneSet.Add(
                new Tombstone<TIdentifier, TEntity> {
                    Identifier = Guid.NewGuid(),
                    EntityIdentifier = entry.Entity.Identifier,
                    GlobalVersion = nextVersion,
                    Cursor = cursor++,
                    DeletedAt = timeProvider.GetUtcNow(),
                    Reason = TombstoneReason.AccessRevoked,
                    Tags = tags,
                }
            );
        }
    }
}
