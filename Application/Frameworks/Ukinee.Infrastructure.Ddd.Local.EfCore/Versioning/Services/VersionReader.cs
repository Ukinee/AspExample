using Microsoft.EntityFrameworkCore;
using Ukinee.Infrastructure.Ddd.Common.Entities;
using Ukinee.Infrastructure.Ddd.Common.EntityFeatures.Contracts;
using Ukinee.Infrastructure.Ddd.Local.EfCore.Core;
using Ukinee.Infrastructure.Ddd.Local.EfCore.Versioning.Contracts;
using Ukinee.Infrastructure.Ddd.Local.EfCore.Versioning.Domain;
using Ukinee.Infrastructure.Ddd.Local.Tombstones;

namespace Ukinee.Infrastructure.Ddd.Local.EfCore.Versioning.Services;

public class VersionReader<TTag, TIdentifier, TEntity>(TaggedDbContext<TTag> context) : IVersionReader<TEntity>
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
