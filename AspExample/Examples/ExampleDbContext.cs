using AspExample.Examples.Setups;
using Microsoft.EntityFrameworkCore;
using Ukinee.Ddd.Common.Storage.EfCore.Context;
using Ukinee.Ddd.Common.Storage.EfCore.Contracts;

namespace AspExample.Examples;

public class ExampleDbContext(IEnumerable<IDatabaseFeature<ExampleTag>> features, DbContextOptions<ExampleDbContext> options)
    : TaggedDbContext<ExampleTag, ExampleDbContext>(features, options);
