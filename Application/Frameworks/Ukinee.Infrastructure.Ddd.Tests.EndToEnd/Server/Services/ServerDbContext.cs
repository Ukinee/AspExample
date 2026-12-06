using Microsoft.EntityFrameworkCore;
using Ukinee.Ddd.Common.Storage.EfCore.Context;
using Ukinee.Ddd.Common.Storage.EfCore.Contracts;
using Ukinee.Infrastructure.Ddd.Tests.EndToEnd.Server.Extensions;

namespace Ukinee.Infrastructure.Ddd.Tests.EndToEnd.Server.Services;

public class ServerDbContext(IEnumerable<IDatabaseFeature<ServerTag>> features, DbContextOptions<ServerDbContext> options)
    : TaggedDbContext<ServerTag, ServerDbContext>(features, options) { }
