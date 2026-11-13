using Microsoft.EntityFrameworkCore;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.EntityFeatures.Contracts;
using Ukinee.Ddd.Extensions.Versioning.Contracts;
using Ukinee.Ddd.Extensions.Versioning.EfCore.Contracts;
using Ukinee.Ddd.Extensions.Versioning.EfCore.Domain;
using Ukinee.Ddd.Local.EfCore.Context;
using Ukinee.Ddd.Local.Tombstones;

namespace Ukinee.Ddd.Extensions.Versioning.EfCore.Services;

public class VersionReader<TTag, TIdentifier, TEntity>(TaggedDbContext<TTag> context)
where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
{
    public async ValueTask<long> GetCurrentVersionAsync(CancellationToken cancellationToken)
    {
        var entry = await context
            .Set<ChangeSequenceEntry>()
            .Where(e => e.Tag == ChangeSequenceEntryUtils<TTag>.Key)
            .SingleOrDefaultAsync(cancellationToken);

        return entry?.Value ?? throw new KeyNotFoundException($"Can't find {nameof(ChangeSequenceEntry)} in {context.GetType()}");
    }

    public async ValueTask<long> GetMinAvailableVersionAsync(CancellationToken cancellationToken)
    {
        return await context.Set<Tombstone<TIdentifier, TEntity>>().MinAsync(t => t.GlobalVersion, cancellationToken);
    }
}
