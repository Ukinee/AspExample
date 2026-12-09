using Microsoft.EntityFrameworkCore;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Storage.EfCore.Context;
using Ukinee.Ddd.Common.Synchronization.Domain;
using Ukinee.Ddd.Common.Versioning.Contracts;
using Ukinee.Ddd.Server.Synchronization.Storage.EfCore.Features;

namespace Ukinee.Ddd.Server.Synchronization.Storage.EfCore.Services;

public class EfCoreVersionReader<TTag, TIdentifier, TEntity>(TaggedDbContext<TTag> context)
where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
where TIdentifier : struct, IEquatable<TIdentifier>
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
