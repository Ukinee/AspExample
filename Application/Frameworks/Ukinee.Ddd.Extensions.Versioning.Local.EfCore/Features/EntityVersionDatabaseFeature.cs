using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.EntityFeatures.Contracts;
using Ukinee.Ddd.Extensions.Versioning.Contracts;
using Ukinee.Ddd.Extensions.Versioning.EfCore.Contracts;
using Ukinee.Ddd.Local.EfCore.Contracts;

namespace Ukinee.Ddd.Extensions.Versioning.EfCore.Features;

public class EntityVersionDatabaseFeature<TTag, TIdentifier, TEntity> :
    IEntityVersionSaveChangesInterceptor<TTag>,
    IDatabaseFeature<TTag>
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
