using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Storage.Contracts;
using Ukinee.Ddd.Common.Synchronization.Domain;
using Ukinee.Ddd.Common.Versioning.Contracts;

namespace Ukinee.Ddd.Server.Synchronization.Storage.EfCore.Features;

public class TombstoneCreatorInterceptorBase<TTag, TIdentifier, TEntity>(
    IEntityAccessTagger<TIdentifier, TEntity> entityAccessTagger,
    TimeProvider timeProvider
)
where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
where TIdentifier : struct, IEquatable<TIdentifier>
{
    protected void CreateTombstones(long nextVersion, DbContext context, CursorCounter cursorCounter, IEnumerable<EntityEntry<TEntity>> entries)
    {
        var now = timeProvider.GetUtcNow();

        var tombstoneSet = context.Set<Tombstone<TIdentifier, TEntity>>();
        ref var cursor = ref cursorCounter.Get<Tombstone<TIdentifier, TEntity>>();

        var prefix = AccessTagPrefix<TTag, TEntity>.Feature(TombstoneTag.FeatureName);

        foreach (var entry in entries)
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
    }
}
