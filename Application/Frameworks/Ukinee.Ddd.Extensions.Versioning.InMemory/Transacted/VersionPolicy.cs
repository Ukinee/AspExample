using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.EntityFeatures.Contracts;
using Ukinee.Ddd.Extensions.Versioning.Contracts;

namespace Ukinee.Ddd.Extensions.Versioning.InMemory.Transacted;

internal static class VersionPolicy<TEntity>
where TEntity : IEntity, IEntityWithVersion<TEntity>
{
    public static long GetVersion(TEntity entity) => entity.GlobalVersion;
    public static int GetCursor(TEntity entity) => entity.Cursor;

    public static TEntity Materialize(TEntity entity, long version, int cursor)
    {
        if (entity.GlobalVersion == version && entity.Cursor == cursor)
            return entity;

        var result = entity.WithVersion(version, cursor);

        if (result.GlobalVersion != version || result.Cursor != cursor)
            throw new InvalidOperationException(
                $"WithVersion did not set GlobalVersion/Cursor to ({version}, {cursor}).");

        return result;
    }
}