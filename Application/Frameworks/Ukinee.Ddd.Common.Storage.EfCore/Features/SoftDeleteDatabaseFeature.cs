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
        throw new NotImplementedException();
    }

    public ValueTask Handle(long nextVersion, DbContext context, DbContextEventData eventData, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
