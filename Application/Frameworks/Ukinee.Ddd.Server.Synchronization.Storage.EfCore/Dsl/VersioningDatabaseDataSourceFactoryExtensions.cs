using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Dsl;
using Ukinee.Ddd.Common.Storage.EfCore.Context;
using Ukinee.Ddd.Common.Storage.EfCore.Contracts;
using Ukinee.Ddd.Common.Storage.EfCore.Dsl;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.Server.Synchronization.Storage.EfCore.Contracts;
using Ukinee.Ddd.Server.Synchronization.Storage.EfCore.Features;
using Ukinee.Dsl.Core.Declarations;
using Ukinee.Dsl.Core.Extensions;

namespace Ukinee.Ddd.Server.Synchronization.Storage.EfCore.Dsl;

public static class VersioningDatabaseDataSourceFactoryExtensions
{
    extension<TTag, TContext>(DatabaseDatasourceDefinition<TTag, TContext> definition)
    where TContext : TaggedDbContext<TTag, TContext>
    {
        public DatabaseDatasourceDefinition<TTag, TContext> SetVersioningSourceOfTruth<T>(
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0,
            string? methodName = null
        )
        where T : class, IDatabaseVersionStrategy<TTag>
        {
            methodName ??= nameof(SetVersioningSourceOfTruth);
            var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
            var featureInformation = new FeatureInformation(DslConstants.Extensions.Versioning.Feature);
            var declarationContext = new DeclarationContext(declarationPlace, featureInformation);

            var feature = definition.GetOrCreate(DslConstants.Core.Storage.Database.Versions, declarationContext);

            feature.AddService<T, IDatabaseVersionStrategy<TTag>>(declarationContext, ServiceLifetime.Singleton);
            feature.AddService<SaveChangesVersionInterceptor<TTag>>(declarationContext, ServiceLifetime.Singleton);
            feature.AddService<VersioningDatabaseFeature<TTag>, IDatabaseFeature<TTag>>(declarationContext, ServiceLifetime.Singleton);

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
