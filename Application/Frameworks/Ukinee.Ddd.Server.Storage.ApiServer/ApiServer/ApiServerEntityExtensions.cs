using System.Runtime.CompilerServices;
using Ukinee.Ddd.Common.Dsl;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.EntityFeatures;
using Ukinee.Ddd.Common.Transport.HttpClient.Domain;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Dsl.Core.Declarations;

namespace Ukinee.Ddd.Server.Storage.ApiServer;

public class ApiServerFeatureBuilderProxy<TTag, TIdentifier, TEntity, TDefinition>(TDefinition definition)
where TIdentifier : struct, IEquatable<TIdentifier>, IRouteParams
where TEntity : class, IEntity<TIdentifier>
where TDefinition : LocalEntityModule<TTag, TIdentifier, TEntity>
{
    public TDefinition Definition => definition;

    public TDefinition Register<TResponse>(
        string baseRoute,
        string suffix,
        Action<ApiServerFeatureBuilder<TTag, TIdentifier, TEntity, TResponse>> apiServerConfigurator,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    {
        if (!baseRoute.EndsWith($"/{suffix}", StringComparison.InvariantCultureIgnoreCase))
            baseRoute += $"/v{suffix}";

        methodName ??= nameof(Register);
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        var featureInformation = new FeatureInformation(DslConstants.Core.Storage.ApiServer.Feature);
        var declarationContext = new DeclarationContext(declarationPlace, featureInformation);

        var feature = new ApiServerDefinition<TTag, TIdentifier, TEntity>(declarationContext, suffix, definition, baseRoute);
        Definition.FeatureNodes.Add(feature);

        var builder = new ApiServerFeatureBuilder<TTag, TIdentifier, TEntity, TResponse>(feature);

        apiServerConfigurator.Invoke(builder);

        return Definition;
    }

    public TDefinition Register(
        string baseRoute,
        string suffix,
        Action<ApiServerFeatureBuilder<TTag, TIdentifier, TEntity, TEntity>> apiServerConfigurator,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    {
        methodName ??= nameof(Register);

        return Register<TEntity>(baseRoute, suffix, apiServerConfigurator, methodName, filePath, lineNumber);
    }

    public TDefinition Register<TResponse>(
        string baseRoute,
        Action<ApiServerFeatureBuilder<TTag, TIdentifier, TEntity, TResponse>> apiServerConfigurator,
        string suffix = "v1",
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    {
        methodName ??= nameof(Register);

        return Register(baseRoute, suffix, apiServerConfigurator, methodName, filePath, lineNumber);
    }

    public TDefinition Register(
        string baseRoute,
        Action<ApiServerFeatureBuilder<TTag, TIdentifier, TEntity, TEntity>> apiServerConfigurator,
        string suffix = "v1",
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    {
        methodName ??= nameof(Register);

        return Register<TEntity>(baseRoute, suffix, apiServerConfigurator, methodName, filePath, lineNumber);
    }
}

public static class ApiEndpointEntityExtensions
{
    //todo: uncomment whenever CS9295 is fixed in this context or write code generator

    // extension<TTag, TIdentifier, TEntity, TDefinition>(TDefinition definition)
    // where TIdentifier : struct, IEquatable<TIdentifier>
    // where TEntity : class, IEntity<TIdentifier>
    // where TDefinition : EntityDefinition<TIdentifier, TEntity>
    // {
    //     public ApiServerFeatureBuilderProxy<TTag, TIdentifier, TEntity, TDefinition> ApiServer => new ApiServerFeatureBuilderProxy<TTag, TIdentifier, TEntity,
    // TDefinition>(this);
    // }

    extension<TTag, TIdentifier, TEntity>(InMemoryEntityModule<TTag, TIdentifier, TEntity> module)
    where TIdentifier : struct, IEquatable<TIdentifier>, IRouteParams
    where TEntity : class, IEntity<TIdentifier>
    {
        public ApiServerFeatureBuilderProxy<TTag, TIdentifier, TEntity, InMemoryEntityModule<TTag, TIdentifier, TEntity>> ApiServer =>
            new ApiServerFeatureBuilderProxy<TTag, TIdentifier, TEntity, InMemoryEntityModule<TTag, TIdentifier, TEntity>>(module);
    }

    extension<TTag, TIdentifier, TEntity>(HardDeletionDatabaseEntityModule<TTag, TIdentifier, TEntity> module)
    where TIdentifier : struct, IEquatable<TIdentifier>, IRouteParams
    where TEntity : class, IEntity<TIdentifier>
    {
        public ApiServerFeatureBuilderProxy<TTag, TIdentifier, TEntity, HardDeletionDatabaseEntityModule<TTag, TIdentifier, TEntity>> ApiServer =>
            new ApiServerFeatureBuilderProxy<TTag, TIdentifier, TEntity, HardDeletionDatabaseEntityModule<TTag, TIdentifier, TEntity>>(module);
    }

    extension<TTag, TIdentifier, TEntity>(SoftDeletionDatabaseEntityModule<TTag, TIdentifier, TEntity> module)
    where TIdentifier : struct, IEquatable<TIdentifier>, IRouteParams
    where TEntity : class, IEntity<TIdentifier>, IEntityWithSoftDelete<TEntity>
    {
        public ApiServerFeatureBuilderProxy<TTag, TIdentifier, TEntity, SoftDeletionDatabaseEntityModule<TTag, TIdentifier, TEntity>> ApiServer =>
            new ApiServerFeatureBuilderProxy<TTag, TIdentifier, TEntity, SoftDeletionDatabaseEntityModule<TTag, TIdentifier, TEntity>>(module);
    }
}
