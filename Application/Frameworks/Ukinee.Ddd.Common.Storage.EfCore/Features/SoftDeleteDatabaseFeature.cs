using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.EntityFeatures;
using Ukinee.Ddd.Common.Storage.EfCore.Contracts;

namespace Ukinee.Ddd.Common.Storage.EfCore.Features;

public class SoftDeleteDatabaseFeature<TTag, TIdentifier, TEntity> : IDatabaseFeature<TTag>
where TEntity : class, IEntity<TIdentifier>, IEntityWithSoftDelete<TEntity>
{
    public void Register(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TEntity>().HasQueryFilter(e => !e.IsDeleted);
    }
}
