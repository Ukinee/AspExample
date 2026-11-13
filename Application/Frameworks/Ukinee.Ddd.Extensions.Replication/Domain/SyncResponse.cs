using Ukinee.Ddd.Common.EntityFeatures.Contracts;

namespace Ukinee.Ddd.Extensions.Replication.Domain;

public class SyncResponse<TIdentifier, TResponse>
{
    public required IReadOnlyCollection<UpdatedVersionedEntry<TIdentifier>> Deleted { get; init; }
    public required IReadOnlyCollection<TResponse> Upsert { get; init; }

    public required SyncCursor NextCursor { get; init; }

    public required bool HasMore { get; init; }
}
