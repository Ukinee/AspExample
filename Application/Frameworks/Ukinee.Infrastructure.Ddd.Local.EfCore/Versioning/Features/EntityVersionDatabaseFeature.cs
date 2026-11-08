using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Ukinee.Infrastructure.Ddd.Common.Entities;
using Ukinee.Infrastructure.Ddd.Common.EntityFeatures.Contracts;
using Ukinee.Infrastructure.Ddd.Local.EfCore.Core;
using Ukinee.Infrastructure.Ddd.Local.EfCore.Versioning.Contracts;

namespace Ukinee.Infrastructure.Ddd.Local.EfCore.Versioning.Features;

public class EntityVersionDatabaseFeature<TTag, TIdentifier, TEntity> :
    IEntityVersionSaveChangesInterceptor<TTag>,
    IEntityDatabaseFeature<TTag>
where TEntity : class, IEntityWithVersion<TEntity>, IEntity<TIdentifier>
{
    public ValueTask Handle(long nextVersion, DbContext context, DbContextEventData eventData, CancellationToken cancellationToken)
    {
        var changedEntries = context
            .ChangeTracker
            .Entries<TEntity>()
            .Where(e => e.State is EntityState.Added or EntityState.Modified);

        var cursor = 1;

        foreach (var entry in changedEntries)
        {
            entry.Property(e => e.GlobalVersion).CurrentValue = nextVersion;
            entry.Property(e => e.Cursor).CurrentValue = cursor;

            cursor++;
        }

        return ValueTask.CompletedTask;
    }

    public void Register(ModelBuilder modelBuilder)
    {
        var builder = modelBuilder.Entity<TEntity>();

        builder.Property(x => x.GlobalVersion).IsConcurrencyToken();
    }
}
