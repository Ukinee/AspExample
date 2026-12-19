using Ukinee.Ddd.Common.Storage.EfCore.Context;
using Ukinee.Ddd.Common.Storage.EfCore.Dsl;

namespace Ukinee.Ddd.Server.Synchronization.Storage.EfCore.Dsl.ProviderSpecifics.Postgres;

public static class PostgresDatabaseDatasourceModuleBuilderExtensions
{
    extension<TTag, TContext>(DatabaseDatasourceDefinition<TTag, TContext> definition)
    where TContext : TaggedDbContext<TTag, TContext>
    {
        public DatabaseDatasourceDefinition<TTag, TContext> RegisterPostgresVersioningSourceOfTruth()
        {
            definition.SetVersioningSourceOfTruth<TTag, TContext, PostgresDatabaseVersionStrategy<TTag>>();

            return definition;
        }
    }
}
