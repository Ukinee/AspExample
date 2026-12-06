using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Extensions.Versioning.Contracts;
using Ukinee.Ddd.Local.EfCore.Contracts;

namespace Ukinee.Ddd.Extensions.Versioning.EfCore.Features;

public class CursorEntry
{
    [MaxLength(128)] public required string Key { get; init; }

    public required long GlobalVersion { get; set; }
    public required int EntityCursor { get; set; }
    public required int TombstoneCursor { get; set; }
}

public class CursorEntryUtils<TTag>
{
    public static string TableName => "__SyncCursors";
}

public class CursorEntryUtils<TTag, TEntity> : CursorEntryUtils<TTag>
{
    public static string Key => $"{typeof(TTag).Name}.{typeof(TEntity).Name}";
}

public class CursorStoreFeature<TTag> : IDatabaseFeature<TTag>
{
    public void Register(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CursorEntry>(b =>
            {
                b.ToTable(CursorEntryUtils<TTag>.TableName);
                b.HasKey(x => x.Key);
            }
        );
    }
}

public class EntityCursorFeature<TTag, TIdentifier, TEntity> : IDatabaseFeature<TTag>
where TIdentifier : struct, IEquatable<TIdentifier>
where TEntity : class, IEntityWithVersion<TEntity>, IEntity<TIdentifier>
{
    public void Register(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CursorEntry>(b =>
            {
                b.HasData(
                    new CursorEntry {
                        Key = CursorEntryUtils<TTag, TEntity>.Key,
                        GlobalVersion = SyncCursor.Empty.GlobalVersion,
                        EntityCursor = SyncCursor.Empty.EntityCursor,
                        TombstoneCursor = SyncCursor.Empty.TombstoneCursor,
                    }
                );
            }
        );
    }
}
