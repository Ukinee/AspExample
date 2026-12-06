using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Storage.EfCore.Context;
using Ukinee.Ddd.Common.Storage.EfCore.Dsl;
using Ukinee.Ddd.Server.Synchronization.Storage.EfCore.Dsl;
using Ukinee.Ddd.Server.Synchronization.Storage.EfCore.Features;

namespace Ukinee.Ddd.Server.Synchronization.Storage.Postgres.Versioning;

public static class PostgresDatabaseDatasourceModuleBuilderExtensions
{
    extension<TTag, TContext>(DatabaseDatasourceDefinition<TTag, TContext> definition)
    where TContext : TaggedDbContext<TTag, TContext>
    {
        public DatabaseDatasourceDefinition<TTag, TContext> RegisterPostgresVersioningSourceOfTruth()
        {
            definition.SetVersioningSourceOfTruth<TTag, TContext, PostgresDatabaseVersionStrategy<TTag>>();

            definition.Configure((sp, builder) =>
                {
                    var interceptor = sp.GetRequiredService<SaveChangesVersionInterceptor<TTag>>();

                    builder.AddInterceptors(interceptor);
                }
            );

            return definition;
        }
    }
}
