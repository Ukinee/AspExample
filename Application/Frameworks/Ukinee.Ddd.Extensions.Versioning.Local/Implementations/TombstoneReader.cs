using System.Linq.Expressions;
using Ardalis.Specification;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Extensions.Versioning.Contracts;
using Ukinee.Ddd.Extensions.Versioning.Domain;
using Ukinee.Ddd.Extensions.Versioning.Local.Contracts;
using Ukinee.Ddd.Local.Contracts;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Extensions.Versioning.Local.Implementations;

public class TombstoneReader<TTag, TIdentifier, TEntity>(
    ITombstoneRepository<TIdentifier, TEntity> tombstoneRepository,
    IEntityAccessTagger<TIdentifier, TEntity> entityAccessTagger
) : ITombstoneReader<TIdentifier, TEntity>
where TIdentifier : struct, IEquatable<TIdentifier>
where TEntity : class, IEntityWithVersion<TEntity>, IEntity<TIdentifier>
{
    public IAsyncEnumerable<Tombstone<TIdentifier, TEntity>> FindManyAsync(
        UserContext userContext,
        Specification<Tombstone<TIdentifier, TEntity>> specification,
        CancellationToken cancellationToken
    )
    {
        var prefix = AccessTagPrefix<TTag, TEntity>.Feature(TombstoneTag.FeatureName);

        var userTags = entityAccessTagger
            .GetTags(userContext)
            .Select(t => t.ToGroupKey(prefix))
            .Distinct()
            .ToList();

        if (userTags.Count == 0)
            return AsyncEnumerable.Empty<Tombstone<TIdentifier, TEntity>>();

        // Entity deleted AND user has access
        // Or
        // Access revoked, user has no access and has revoked tags

        Expression<Func<Tombstone<TIdentifier, TEntity>, bool>> accessFilter = t => t.Reason == TombstoneReason.Deleted
                                                                                    && t.Tags.Any(tag => tag.Kind == TombstoneTagKind.Access
                                                                                                         && userTags.Contains(tag.TagKey)
                                                                                    )
                                                                                    ||
                                                                                    t.Reason == TombstoneReason.AccessRevoked
                                                                                    && t.Tags.Any(tag => tag.Kind == TombstoneTagKind.Revoked
                                                                                                         && userTags.Contains(tag.TagKey)
                                                                                    )
                                                                                    && !t.Tags.Any(tag => tag.Kind == TombstoneTagKind.Access
                                                                                                          && userTags.Contains(tag.TagKey)
                                                                                    );

        return tombstoneRepository.FindManyAsync(specification, accessFilter, cancellationToken);
    }
}
