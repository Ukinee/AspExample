using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.Common.Storage.EfCore.Context;
using Ukinee.Dsl.Core.Declarations;
using Ukinee.Dsl.Core.Extensions;

namespace Ukinee.Ddd.Common.Storage.EfCore.Dsl;

public class LocalDatabaseDddConstants
{
    public const string TaggedDatabaseFeature = "Core.Ddd.Storage.TaggedDatabase";
    public const string SyncCursor = "Extensions.Versioning.Database.SyncCursor";
    public const string Versions = "Extensions.Versioning.Database.VersionFeatures";
}

public class DatabaseModuleDatasourceBuilder<TTag>(ModuleDefinition<TTag> module)
{
    public ModuleDefinition<TTag> Register<TContext>(
        Action<DatabaseDatasourceDefinition<TTag, TContext>> databaseConfigurator,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TContext : TaggedDbContext<TTag, TContext>
    {
        methodName ??= nameof(Register);
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        var declarationContext = new DeclarationContext(declarationPlace, null);

        if (typeof(TContext).IsAbstract)
            throw new ArgumentException("Cannot register abstract class.", nameof(TContext));

        var definition = new DatabaseDatasourceDefinition<TTag, TContext>(declarationContext);
        module.Extensions.Add(definition);

        var feature = definition.GetOrCreate(LocalDatabaseDddConstants.TaggedDatabaseFeature, declarationContext);

        feature.AddService<TContext, TaggedDbContext<TTag>>(declarationContext, ServiceLifetime.Scoped);
        feature.AddService<TaggedDbContextFactoryWrapper<TContext>, IDbContextFactory<TaggedDbContext<TTag>>>(declarationContext, ServiceLifetime.Singleton);

        databaseConfigurator?.Invoke(definition);

        return module;
    }

    public class TaggedDbContextFactoryWrapper<TContext>(IDbContextFactory<TContext> factory) : IDbContextFactory<TaggedDbContext<TTag>>
    where TContext : TaggedDbContext<TTag>
    {
        public TaggedDbContext<TTag> CreateDbContext()
        {
            return factory.CreateDbContext();
        }
    }
}

public static class DatabaseDatasourceModuleBuilderExtensions
{
    extension<TTag>(ModuleDefinition<TTag> module)
    {
        public DatabaseModuleDatasourceBuilder<TTag> DatabaseDatasource => new DatabaseModuleDatasourceBuilder<TTag>(module);
    }
}
