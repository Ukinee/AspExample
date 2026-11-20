using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Ukinee.Ddd.Common.Dsl;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.UseCases;
using Ukinee.Ddd.DependencyInjection.Utils;
using Ukinee.Ddd.External.Api.Domain;
using Ukinee.Ddd.External.Api.GatewayServices;
using Ukinee.Ddd.External.Api.UseCaseServicesAdapters;
using Ukinee.Ddd.External.Contracts;

namespace Ukinee.Ddd.External.Api.Dsl;

public class RemoteDddBuilder<TTag, TIdentifier, TEntity, TResponse> :
    IMapServiceRegisterer<TTag, TIdentifier, TEntity, TResponse>
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>, IRouteParams
{
    private DddBuilder<TTag, TIdentifier, TEntity> _builder;

    public RemoteDddBuilder(DddBuilder<TTag, TIdentifier, TEntity> builder)
    {
        _builder = builder;
    }

    public DddDefinition<TIdentifier, TEntity> Feature => _builder.Feature;

    RemoteDddBuilder<TTag, TIdentifier, TEntity, TResponse> IMapServiceRegisterer<TTag, TIdentifier, TEntity, TResponse>.WithMapper<TImplementation>()
    {
        Feature.Extensions.Add(collection => collection.TryAddSingleton<IMapService<TResponse, TEntity>, TImplementation>());

        return this;
    }

    public RemoteDddBuilder<TTag, TIdentifier, TEntity, TResponse> AddCreateUseCase<TCreatePayload>()
    {
        IEnumerable<ServiceDescriptor> extensions = [
            ..PayloadHelper.Service<
                IExternalGatewayCreator<TIdentifier, TCreatePayload, TResponse>,
                HttpGatewayCreator<TTag, TIdentifier, TCreatePayload, TEntity, TResponse>
            >(_builder.ServiceLifetime),
        ];

        _builder
            .AddEntityCreateFeature<ExternalGatewayPayloadCreateAdapter<TIdentifier, TCreatePayload, TEntity, TResponse>, TCreatePayload,
                CreateEntityUseCase<TEntity, TCreatePayload>>(extensions);

        return this;
    }

    public RemoteDddBuilder<TTag, TIdentifier, TEntity, TResponse> AddPayloadEntityUpdateFeature<TUpdatePayload>()
    {
        IEnumerable<ServiceDescriptor> extensions = [
            ..PayloadHelper.Service<
                IExternalGatewayUpdater<TIdentifier, TUpdatePayload, TResponse>,
                HttpGatewayUpdater<TTag, TIdentifier, TUpdatePayload, TEntity, TResponse>>(_builder.ServiceLifetime),
        ];

        _builder
            .AddPayloadEntityUpdateFeature<ExternalGatewayPayloadUpdaterAdapter<TIdentifier, TUpdatePayload, TEntity, TResponse>, TUpdatePayload,
                UpdateEntityUseCase<TIdentifier, TEntity, TUpdatePayload>>(extensions);

        return this;
    }

    public RemoteDddBuilder<TTag, TIdentifier, TEntity, TResponse> SetGetOrCreateFeature<TCreatePayload>()
    {
        _builder.SetGetOrCreateFeature<
            ExternalGatewayPayloadCreateAdapter<TIdentifier, TCreatePayload, TEntity, TResponse>,
            TCreatePayload,
            GetOrCreateEntityUseCase<TIdentifier, TEntity, TCreatePayload>
        >();

        return this;
    }
}

public interface IMapServiceRegisterer<TTag, TIdentifier, TEntity, TResponse>
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>, IRouteParams
{
    public RemoteDddBuilder<TTag, TIdentifier, TEntity, TResponse> WithMapper<TImplementation>()
    where TImplementation : class, IMapService<TResponse, TEntity>;
}
