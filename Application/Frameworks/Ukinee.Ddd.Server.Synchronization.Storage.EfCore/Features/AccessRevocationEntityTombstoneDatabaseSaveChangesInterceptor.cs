using System.Collections.Immutable;
using Microsoft.EntityFrameworkCore;
using Ukinee.DbAccess.Extensions;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Storage.Contracts;
using Ukinee.Ddd.Common.Synchronization.Domain;
using Ukinee.Ddd.Common.Versioning.Contracts;
using Ukinee.Ddd.Server.Synchronization.Storage.EfCore.Contracts;

namespace Ukinee.Ddd.Server.Synchronization.Storage.EfCore.Features;

public class AccessRevocationEntityTombstoneDatabaseSaveChangesInterceptor<TTag, TIdentifier, TEntity>(
    IEntityAccessTagger<TIdentifier, TEntity> entityAccessTagger,
    TimeProvider timeProvider
) : IEntityVersionSaveChangesInterceptor<TTag>
where TEntity : class, IEntityWithVersion<TEntity>, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
{
    public async ValueTask Handle(
        long nextVersion,
        DbContext context,
        CursorCounter cursorCounter,
        CancellationToken ct
    )
    {
        throw new NotImplementedException("this approach will not work with nav properties");
        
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
        ref var cursor = ref cursorCounter.Get<Tombstone<TIdentifier, TEntity>>();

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