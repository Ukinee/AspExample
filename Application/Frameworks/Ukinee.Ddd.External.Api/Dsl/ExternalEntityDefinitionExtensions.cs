using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Dsl;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.UseCases;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.DependencyInjection.Utils;
using Ukinee.Ddd.External.Api.Domain;
using Ukinee.Ddd.External.Api.GatewayServices;
using Ukinee.Ddd.External.Api.UseCaseServicesAdapters;
using Ukinee.Ddd.External.Contracts;

namespace Ukinee.Ddd.External.Api.Dsl;

public class RemoteDddBuilderProxy<TTag, TIdentifier, TEntity>(RemoteEntityDefinition<TTag, TIdentifier, TEntity> definition)
where TIdentifier : struct, IEquatable<TIdentifier>, IRouteParams
where TEntity : class, IEntity<TIdentifier>

{
    public RemoteEntityDefinition<TTag, TIdentifier, TEntity> RegisterReadOnly<TResponse>(
        Func<IMapServiceRegisterer<TTag, TIdentifier, TEntity, TResponse>, RemoteDddBuilder<TTag, TIdentifier, TEntity, TResponse>>
            factory
    )
    where TResponse : class
    {
        var feature = new DddDefinition<TIdentifier, TEntity>();
        var builder = new DddBuilder<TTag, TIdentifier, TEntity>(feature, ServiceLifetime.Scoped, true);

        var extensions = PayloadHelper
            .Service<IExternalGatewayReader<TIdentifier, TResponse>, HttpGatewayReader<TTag, TIdentifier, TEntity, TResponse>>(ServiceLifetime.Scoped);

        builder.OverwriteEntityReader<ExternalGatewayReaderAdapter<TIdentifier, TEntity, TResponse>, GetEntityUseCase<TIdentifier, TEntity>>(extensions);
        builder.OverwriteIdentifierReader<ExternalGatewayReaderAdapter<TIdentifier, TEntity, TResponse>, GetEntityUseCase<TIdentifier, TEntity>>();

        var remoteBuilder = new RemoteDddBuilder<TTag, TIdentifier, TEntity, TResponse>(builder);
        factory.Invoke(remoteBuilder);

        definition.Features.Add(remoteBuilder.Feature);

        return definition;
    }

    public RemoteEntityDefinition<TTag, TIdentifier, TEntity> Register<TResponse>(
        Func<IMapServiceRegisterer<TTag, TIdentifier, TEntity, TResponse>, RemoteDddBuilder<TTag, TIdentifier, TEntity, TResponse>> factory
    )
    where TResponse : class
    {
        var feature = new DddDefinition<TIdentifier, TEntity>();
        var builder = new DddBuilder<TTag, TIdentifier, TEntity>(feature, ServiceLifetime.Scoped, true);

        var extensions = PayloadHelper
            .Service<IExternalGatewayReader<TIdentifier, TResponse>, HttpGatewayReader<TTag, TIdentifier, TEntity, TResponse>>(ServiceLifetime.Scoped);

        builder.OverwriteEntityReader<ExternalGatewayReaderAdapter<TIdentifier, TEntity, TResponse>, GetEntityUseCase<TIdentifier, TEntity>>(extensions);
        builder.OverwriteIdentifierReader<ExternalGatewayReaderAdapter<TIdentifier, TEntity, TResponse>, GetEntityUseCase<TIdentifier, TEntity>>();
        builder.OverwriteEntityRemover<ExternalGatewayRemoveAdapter<TIdentifier, TEntity>, RemoveEntityUseCase<TIdentifier, TEntity>>();

        var remoteBuilder = new RemoteDddBuilder<TTag, TIdentifier, TEntity, TResponse>(builder);
        factory.Invoke(remoteBuilder);

        definition.Features.Add(remoteBuilder.Feature);

        return definition;
    }
}

public static class ExternalEntityDefinitionExtensions
{
    extension<TTag, TIdentifier, TEntity>(RemoteEntityDefinition<TTag, TIdentifier, TEntity> definition)
    where TIdentifier : struct, IEquatable<TIdentifier>, IRouteParams
    where TEntity : class, IEntity<TIdentifier>
    {
        public RemoteDddBuilderProxy<TTag, TIdentifier, TEntity> Ddd => new RemoteDddBuilderProxy<TTag, TIdentifier, TEntity>(definition);

        public RemoteEntityDefinition<TTag, TIdentifier, TEntity> WithServices(Action<IServiceCollection> action)
        {
            definition.Services.Add(action);

            return definition;
        }
    }
}
