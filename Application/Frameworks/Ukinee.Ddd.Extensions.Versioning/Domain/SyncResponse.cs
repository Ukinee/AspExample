using Ukinee.Ddd.Common.EntityFeatures.Contracts;
using Ukinee.Ddd.Extensions.Versioning.Contracts;

namespace Ukinee.Ddd.Extensions.Versioning.Domain;

public class SyncResponse<TIdentifier, TResponse>
{
    public required IReadOnlyCollection<UpdatedVersionedEntry<TIdentifier>> Deleted { get; init; }
    public required IReadOnlyCollection<TResponse> Upsert { get; init; }

    public required SyncCursor NextCursor { get; init; }

    public required bool HasMore { get; init; }
}
