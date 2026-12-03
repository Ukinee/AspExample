using Ukinee.Ddd.Common.EntityFeatures.Contracts;
using Ukinee.Ddd.Extensions.Versioning.Contracts;

namespace Ukinee.Ddd.Extensions.Versioning.Domain;

public class SyncResponse<TTombstone, TEntity>
{
    public required IReadOnlyCollection<TTombstone> Tombstones { get; init; }
    public required IReadOnlyCollection<TEntity> Upsert { get; init; }

    public required SyncCursor NextCursor { get; init; }

    public required bool HasMore { get; init; }
}
