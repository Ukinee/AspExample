using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.DependencyInjection.Extensions;
using Ukinee.Ddd.Extensions.Versioning.EfCore.Contracts;
using Ukinee.Ddd.Extensions.Versioning.EfCore.Features;
using Ukinee.Ddd.Extensions.Versioning.EfCore.Services;
using Ukinee.Ddd.Local.EfCore.Context;
using Ukinee.Ddd.Local.EfCore.Contracts;
using Ukinee.Ddd.Local.EfCore.Dsl;

namespace Ukinee.Ddd.Extensions.Versioning.EfCore.Dsl;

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

            var feature = definition.GetOrCreate(LocalDatabaseDddConstants.Versions, declarationPlace);

            feature.AddService<T, IDatabaseVersionStrategy<TTag>>(declarationPlace, ServiceLifetime.Singleton);
            feature.AddService<SaveChangesVersionInterceptor<TTag>>(declarationPlace, ServiceLifetime.Singleton);
            feature.AddService<VersioningDatabaseFeature<TTag>, IDatabaseFeature<TTag>>(declarationPlace, ServiceLifetime.Singleton);

            return definition;
        }
    }
}
