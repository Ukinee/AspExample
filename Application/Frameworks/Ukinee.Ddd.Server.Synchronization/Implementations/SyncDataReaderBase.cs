using System.Diagnostics;
using Ardalis.Specification;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Storage.Contracts;
using Ukinee.Ddd.Common.Synchronization.Domain;
using Ukinee.Ddd.Common.Utils.Extensions;
using Ukinee.Ddd.Common.Versioning.Contracts;
using Ukinee.Ddd.Server.Synchronization.Contracts;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Server.Synchronization.Implementations;

public abstract class SyncDataReaderBase<TIdentifier, TEntity, TTombstone>(
    ITombstoneReader<TIdentifier, TEntity> tombstoneReader,
    ILocalReader<TIdentifier, TEntity> localReader
) : ISyncDataReader<TIdentifier, TEntity, TTombstone>
where TEntity : class, IEntityWithVersion<TEntity>, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
where TTombstone : ITombstone<TIdentifier, TEntity>
{
    private readonly record struct MergeResult(List<MergeItem> Items, bool HasMore);

    private abstract record MergeItem;
    private record EntityItem(TEntity Entity) : MergeItem;
    private record TombstoneItem(Tombstone<TIdentifier, TEntity> Tombstone) : MergeItem;

    public async Task<SyncResponse<TTombstone, TEntity>> ReadPage(
        UserContext userContext,
        SyncCursor cursor,
        int maxEntries,
        CancellationToken cancellationToken
    )
    {
        var entitySpecification = Specification
            .For<TEntity>()
            .Where(e => e.GlobalVersion > cursor.GlobalVersion || e.GlobalVersion == cursor.GlobalVersion && e.Cursor > cursor.EntityCursor)
            .OrderBy(e => e.GlobalVersion)
            .ThenBy(e => e.Cursor)
            .Take(maxEntries + 1)
            .Specification;

        var entities = await localReader.FindManyAsync(userContext, entitySpecification, cancellationToken).ToListAsync(cancellationToken);

        var tombstoneSpecification = Specification
            .For<Tombstone<TIdentifier, TEntity>>()
            .Where(e => e.GlobalVersion > cursor.GlobalVersion || e.GlobalVersion == cursor.GlobalVersion && e.Cursor > cursor.TombstoneCursor)
            .OrderBy(e => e.GlobalVersion)
            .ThenBy(e => e.Cursor)
            .Take(maxEntries + 1)
            .Specification;

        var tombstones = await tombstoneReader
            .FindManyAsync(userContext, tombstoneSpecification, cancellationToken)
            .ToListAsync(cancellationToken);

        var mergedResult = MergeOrdered(entities, tombstones, maxEntries);

        var next = mergedResult.Items.Count > 0
            ? AdvanceCursor(mergedResult.Items[^1])
            : cursor;

        if (mergedResult.HasMore)
            Debug.Assert(next != cursor, "next != cursor. Cursor must move when we have more entities to give");

        return new SyncResponse<TTombstone, TEntity> {
            Upsert = mergedResult.Items.OfType<EntityItem>().Select(x => x.Entity).ToList(),
            Tombstones = mergedResult
                .Items
                .OfType<TombstoneItem>()
                .Select(t => ToTombstone(t.Tombstone))
                .ToList(),
            NextCursor = next,
            HasMore = mergedResult.HasMore,
        };
    }

    protected abstract TTombstone ToTombstone(Tombstone<TIdentifier, TEntity> tombstone);

    /// <summary>
    /// In MergeOrdered we sort by OrderByWeight and EntityItem goes before TombstoneItem,
    ///     so if last item is EntityItem - there may be more of it.
    /// If last item is TombstoneItem - there is no EntityItem with same GlobalVersion.
    /// </summary>
    private SyncCursor AdvanceCursor(MergeItem mergeItem)
    {
        return mergeItem switch {
            EntityItem e => new SyncCursor(e.Entity.GlobalVersion, e.Entity.Cursor, SyncCursor.Start),
            TombstoneItem t => new SyncCursor(t.Tombstone.GlobalVersion, int.MaxValue, t.Tombstone.Cursor),
        };
    }

    private static MergeResult MergeOrdered(
        List<TEntity> entities,
        List<Tombstone<TIdentifier, TEntity>> tombstones,
        int maxEntries
    )
    {
        if (entities.Count == 0 && tombstones.Count == 0)
            return new MergeResult([], false);

        var items = new List<MergeItem>(Math.Min(maxEntries, entities.Count + tombstones.Count));
        var entityIndex = 0;
        var tombstoneIndex = 0;

        while (items.Count < maxEntries && (entityIndex < entities.Count || tombstoneIndex < tombstones.Count))
        {
            if (entityIndex >= entities.Count) // no more entities
            {
                items.Add(new TombstoneItem(tombstones[tombstoneIndex++]));
            }
            else if (tombstoneIndex >= tombstones.Count) // no more tombstones
            {
                items.Add(new EntityItem(entities[entityIndex++]));
            }
            else if (entities[entityIndex].GlobalVersion <= tombstones[tombstoneIndex].GlobalVersion) // entities go before tombstones
            {
                items.Add(new EntityItem(entities[entityIndex++]));
            }
            else
            {
                items.Add(new TombstoneItem(tombstones[tombstoneIndex++]));
            }
        }

        var hasMore = entityIndex < entities.Count || tombstoneIndex < tombstones.Count;

        return new MergeResult(items, hasMore);
    }
}
