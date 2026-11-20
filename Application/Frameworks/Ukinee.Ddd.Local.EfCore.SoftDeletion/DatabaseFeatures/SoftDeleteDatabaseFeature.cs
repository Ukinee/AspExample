using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.EntityFeatures.Contracts;
using Ukinee.Ddd.Local.EfCore.Contracts;

namespace Ukinee.Ddd.Local.EfCore.SoftDeletion.DatabaseFeatures;

public class SoftDeleteDatabaseFeature<TTag, TIdentifier, TEntity> : IDatabaseFeature<TTag>
where TEntity : class, IEntity<TIdentifier>, IEntityWithSoftDelete<TEntity>
{
    public void Register(ModelBuilder modelBuilder)
    {
        throw new NotImplementedException();
    }

    public ValueTask Handle(long nextVersion, DbContext context, DbContextEventData eventData, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
