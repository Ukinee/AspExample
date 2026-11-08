using Microsoft.EntityFrameworkCore;

namespace Ukinee.Infrastructure.Ddd.Local.EfCore.Core;

public abstract class TaggedDbContext<TTag>(
    IEnumerable<IEntityDatabaseFeature<TTag>> features,
    DbContextOptions options
) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        foreach (var feature in features)
        {
            feature.Register(modelBuilder);
        }
    }
}

public abstract class TaggedDbContext<TTag, TContext>(
    IEnumerable<IEntityDatabaseFeature<TTag>> features,
    DbContextOptions<TContext> options
) : TaggedDbContext<TTag>(features, options)
where TContext : DbContext;
