using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Ukinee.Common.Identifiers.Attributes;
using Ukinee.Infrastructure.Ddd.Common.Entities;

namespace Ukinee.Infrastructure.Ddd.Local.EfCore.Core;

public class EntityDatabaseFeature<TIdentifier, TEntity, TTag> : IEntityDatabaseFeature<TTag>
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
