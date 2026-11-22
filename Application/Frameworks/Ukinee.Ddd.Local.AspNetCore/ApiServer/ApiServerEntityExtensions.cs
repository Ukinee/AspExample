using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.EntityFeatures.Contracts;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.External.Api.Domain;

namespace Ukinee.Ddd.Local.AspNetCore;

public class ApiServerFeatureBuilderProxy<TTag, TIdentifier, TEntity, TDefinition>(TDefinition definition)
where TIdentifier : struct, IEquatable<TIdentifier>, IRouteParams
where TEntity : class, IEntity<TIdentifier>
where TDefinition : EntityDefinition<TTag, TIdentifier, TEntity>
{
    public TDefinition Definition { get; } = definition;

    public TDefinition Register<TResponse>(
        string baseRoute,
        Action<ApiServerFeatureBuilder<TIdentifier, TEntity, TResponse>> apiServerConfigurator
    )
    {
        var feature = new ApiServerDefinition {
            BaseRoute = baseRoute,
            Tag = $"{typeof(TEntity).Name}Tag",
        };

        var builder = new ApiServerFeatureBuilder<TIdentifier, TEntity, TResponse>(feature);

        apiServerConfigurator.Invoke(builder);

        Definition.Features.Add(builder.Feature);

        return Definition;
    }

    public TDefinition Register(
        string baseRoute,
        Action<ApiServerFeatureBuilder<TIdentifier, TEntity, TEntity>> apiServerConfigurator
    )
    {
        return Register<TEntity>(baseRoute, apiServerConfigurator);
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

    extension<TTag, TIdentifier, TEntity>(InMemoryEntityDefinition<TTag, TIdentifier, TEntity> definition)
    where TIdentifier : struct, IEquatable<TIdentifier>, IRouteParams
    where TEntity : class, IEntity<TIdentifier>
    {
        public ApiServerFeatureBuilderProxy<TTag, TIdentifier, TEntity, InMemoryEntityDefinition<TTag, TIdentifier, TEntity>> ApiServer =>
            new ApiServerFeatureBuilderProxy<TTag, TIdentifier, TEntity, InMemoryEntityDefinition<TTag, TIdentifier, TEntity>>(definition);
    }

    extension<TTag, TIdentifier, TEntity>(HardDeletionDatabaseEntityDefinition<TTag, TIdentifier, TEntity> definition)
    where TIdentifier : struct, IEquatable<TIdentifier>, IRouteParams
    where TEntity : class, IEntity<TIdentifier>
    {
        public ApiServerFeatureBuilderProxy<TTag, TIdentifier, TEntity, HardDeletionDatabaseEntityDefinition<TTag, TIdentifier, TEntity>> ApiServer =>
            new ApiServerFeatureBuilderProxy<TTag, TIdentifier, TEntity, HardDeletionDatabaseEntityDefinition<TTag, TIdentifier, TEntity>>(definition);
    }

    extension<TTag, TIdentifier, TEntity>(SoftDeletionDatabaseEntityDefinition<TTag, TIdentifier, TEntity> definition)
    where TIdentifier : struct, IEquatable<TIdentifier>, IRouteParams
    where TEntity : class, IEntity<TIdentifier>, IEntityWithSoftDelete<TEntity>
    {
        public ApiServerFeatureBuilderProxy<TTag, TIdentifier, TEntity, SoftDeletionDatabaseEntityDefinition<TTag, TIdentifier, TEntity>> ApiServer =>
            new ApiServerFeatureBuilderProxy<TTag, TIdentifier, TEntity, SoftDeletionDatabaseEntityDefinition<TTag, TIdentifier, TEntity>>(definition);
    }
}