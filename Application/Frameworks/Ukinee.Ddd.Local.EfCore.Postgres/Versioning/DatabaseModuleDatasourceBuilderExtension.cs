using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Extensions.Versioning.EfCore.Dsl;
using Ukinee.Ddd.Extensions.Versioning.EfCore.Services;
using Ukinee.Ddd.Local.EfCore.Context;
using Ukinee.Ddd.Local.EfCore.Dsl;

namespace Ukinee.Ddd.Local.EfCore.Postgres.Versioning;

public static class PostgresDatabaseDatasourceModuleBuilderExtensions
{
    extension<TTag, TContext>(DatabaseDataSourceFactory<TTag, TContext> factory)
    where TContext : TaggedDbContext<TTag, TContext>
    {
        public DatabaseDataSourceFactory<TTag, TContext> RegisterPostgresVersioning()
        {
            factory.SetVersioning<TTag, TContext, PostgresVersionStrategy<TTag>>();

            factory.ConfigureContext((sp, builder) =>
                {
                    var interceptor = sp.GetRequiredService<SaveChangesVersionInterceptor<TTag>>();

                    builder.AddInterceptors(interceptor);
                }
            );

            return factory;
        }
    }
}
