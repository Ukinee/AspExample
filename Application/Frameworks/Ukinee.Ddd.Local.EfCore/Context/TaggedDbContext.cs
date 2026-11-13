using Microsoft.EntityFrameworkCore;
using Ukinee.Ddd.Local.EfCore.Contracts;

namespace Ukinee.Ddd.Local.EfCore.Context;

public abstract class TaggedDbContext<TTag>(
    IEnumerable<IDatabaseFeature<TTag>> features,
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
    IEnumerable<IDatabaseFeature<TTag>> features,
    DbContextOptions<TContext> options
) : TaggedDbContext<TTag>(features, options)
where TContext : DbContext;
