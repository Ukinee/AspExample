using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Extensions.Versioning.EfCore.Dsl;
using Ukinee.Ddd.Extensions.Versioning.EfCore.Services;
using Ukinee.Ddd.Local.EfCore.Context;
using Ukinee.Ddd.Local.EfCore.Dsl;

namespace Ukinee.Ddd.Extensions.Versioning.Local.Postgres.Versioning;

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
