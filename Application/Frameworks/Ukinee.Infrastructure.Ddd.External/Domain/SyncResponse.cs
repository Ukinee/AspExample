using Ukinee.Infrastructure.Ddd.Common.EntityFeatures.Contracts;

namespace Ukinee.Infrastructure.Ddd.External.Domain;

public class SyncResponse<TIdentifier, TResponse>
{
    public required IReadOnlyCollection<UpdatedVersionedEntry<TIdentifier>> Deleted { get; init; }
    public required IReadOnlyCollection<TResponse> Upsert { get; init; }

    public required SyncCursor NextCursor { get; init; }

    public required bool HasMore { get; init; }
}
