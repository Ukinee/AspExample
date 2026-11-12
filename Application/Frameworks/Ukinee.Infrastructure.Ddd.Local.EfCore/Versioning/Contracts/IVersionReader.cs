using Ardalis.Specification;
using Ukinee.Infrastructure.Ddd.Common.Entities;
using Ukinee.Infrastructure.Ddd.Common.EntityFeatures.Contracts;
using Ukinee.Infrastructure.Ddd.Common.EntityFeatures.Extensions;
using Ukinee.Infrastructure.Ddd.External.Domain;
using Ukinee.Infrastructure.Ddd.Local.EfCore.Versioning.Domain;
using Ukinee.Infrastructure.Ddd.Local.Tombstones;
using Ukinee.Infrastructure.Ddd.Local.UseCaseServices.Contracts;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Infrastructure.Ddd.Local.EfCore.Versioning.Contracts;

public interface IVersionReader<TEntity>
where TEntity : class, IEntity, IEntityWithVersion<TEntity>
{
    ValueTask<long> GetCurrentVersionAsync(CancellationToken cancellationToken);
    ValueTask<long> GetMinAvailableVersionAsync(CancellationToken cancellationToken);
}

public interface ITombstoneReader<TIdentifier, TEntity>
where TEntity : class, IEntityWithVersion<TEntity>, IEntity<TIdentifier>
where TIdentifier : notnull
{
    public IAsyncEnumerable<Tombstone<TIdentifier, TEntity>> FindManyAsync(
        UserContext userContext,
        Specification<Tombstone<TIdentifier, TEntity>> specification,
        CancellationToken cancellationToken
    );
}

public class GetEntitiesSyncDataUseCase<TIdentifier, TEntity>(
    ITombstoneReader<TIdentifier, TEntity> tombstoneReader,
    ITrackedReader<TIdentifier, TEntity> trackedReader
)
where TEntity : class, IEntityWithVersion<TEntity>, IEntity<TIdentifier>
where TIdentifier : notnull
{
    private readonly record struct MergeResult(List<MergeItem> Items, bool HasMore);

    private abstract record MergeItem;
    private record EntityItem(TEntity Entity) : MergeItem;
    private record TombstoneItem(Tombstone<TIdentifier, TEntity> Tombstone) : MergeItem;

    public async Task<SyncResponse<TIdentifier, TEntity>> Execute(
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

        var entities = await trackedReader.FindManyAsync(userContext, entitySpecification, cancellationToken).ToListAsync(cancellationToken);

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
            ? AdvanceCursor(cursor, mergedResult.Items[^1])
            : cursor;

        return new SyncResponse<TIdentifier, TEntity> {
            Upsert = mergedResult.Items.OfType<EntityItem>().Select(x => x.Entity).ToList(),
            Deleted = mergedResult
                .Items
                .OfType<TombstoneItem>()
                .Select(t => new UpdatedVersionedEntry<TIdentifier>(t.Tombstone.EntityIdentifier, t.Tombstone.GlobalVersion))
                .ToList(),
            NextCursor = next,
            HasMore = mergedResult.HasMore,
        };
    }

    /// <summary>
    /// In MergeOrdered we sort by OrderByWeight and EntityItem goes before TombstoneItem,
    ///     so if last item is EntityItem - there may be more of it.
    /// If last item is TombstoneItem - there is no EntityItem with same GlobalVersion.
    /// </summary>
    private SyncCursor AdvanceCursor(SyncCursor cursor, MergeItem mergeItem)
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
