using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Identifiers.Attributes;
using Ukinee.Ddd.Common.Storage.EfCore.Contracts;

namespace Ukinee.Ddd.Common.Storage.EfCore.Features;

public class EntityDatabaseFeature<TTag, TIdentifier, TEntity> : IDatabaseFeature<TTag>
where TEntity : class, IEntity<TIdentifier>
{
    public void Register(ModelBuilder modelBuilder)
    {
        var builder = modelBuilder.Entity<TEntity>();

        var attribute = typeof(TIdentifier).GetCustomAttribute<IdentifierAttribute>();

        if (attribute == null)
        {
            builder.HasKey(entity => entity.Identifier);

            return;
        }

        builder.HasKey(attribute.Order);
        builder.Ignore(entity => entity.Identifier);
    }
}
