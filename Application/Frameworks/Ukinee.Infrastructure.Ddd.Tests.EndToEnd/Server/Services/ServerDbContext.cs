using Microsoft.EntityFrameworkCore;
using Ukinee.Infrastructure.Ddd.Local.EfCore.Core;
using Ukinee.Infrastructure.Ddd.Tests.EndToEnd.Server.Extensions;

namespace Ukinee.Infrastructure.Ddd.Tests.EndToEnd.Server.Services;

public class ServerDbContext(IEnumerable<IEntityDatabaseFeature<ServerTag>> features, DbContextOptions<ServerDbContext> options)
    : TaggedDbContext<ServerTag, ServerDbContext>(features, options) { }
