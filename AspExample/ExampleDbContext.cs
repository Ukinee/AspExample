using Microsoft.EntityFrameworkCore;
using Ukinee.Ddd.Local.EfCore.Context;
using Ukinee.Ddd.Local.EfCore.Contracts;

namespace AspExample;

public class ExampleDbContext(IEnumerable<IDatabaseFeature<ExampleTag>> features, DbContextOptions<ExampleDbContext> options)
    : TaggedDbContext<ExampleTag, ExampleDbContext>(features, options) { }
