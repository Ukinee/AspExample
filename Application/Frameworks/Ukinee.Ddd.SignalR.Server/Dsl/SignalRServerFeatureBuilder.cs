using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.EventBuses.Events;
using Ukinee.Ddd.DependencyInjection.Utils;
using Ukinee.Ddd.SignalR.Server.Contracts;
using Ukinee.Ddd.SignalR.Server.Services;

namespace Ukinee.Ddd.SignalR.Server.Dsl;

public class SignalRServerFeatureBuilder<THub, TTag, TIdentifier, TEntity, TRequest> :
    IGroupRoutingResolverRegisterer<THub, TTag, TIdentifier, TEntity, TRequest>,
    IAccessValidationServiceRegisterer<THub, TTag, TIdentifier, TEntity, TRequest>
where TEntity : class, IEntity<TIdentifier>
where THub : HubBase
where TRequest : ISignalRSubscribeRequest
{
    internal readonly SignalRServerDefinition<THub> Feature;

    public SignalRServerFeatureBuilder(SignalRServerDefinition<THub> feature)
    {
        Feature = feature;

        Feature.AddServices(sc => sc.AddSingleton<IHubService<TIdentifier, TEntity, TRequest>, HubService<TIdentifier, TEntity, TRequest>>());
        Feature.AddServices(sc => sc.AddSingleton<INotificationHandler<CreatedDomainEvent<TIdentifier, TEntity>>, SignalRLocalDomainEventReceiver<TIdentifier, TEntity>>());
        Feature.AddServices(sc => sc.AddSingleton<INotificationHandler<UpdatedDomainEvent<TIdentifier, TEntity>>, SignalRLocalDomainEventReceiver<TIdentifier, TEntity>>());
        Feature.AddServices(sc => sc.AddSingleton<INotificationHandler<DeletedDomainEvent<TIdentifier, TEntity>>, SignalRLocalDomainEventReceiver<TIdentifier, TEntity>>());
    }

    IAccessValidationServiceRegisterer<THub, TTag, TIdentifier, TEntity, TRequest>
        IGroupRoutingResolverRegisterer<THub, TTag, TIdentifier, TEntity, TRequest>.SetGroupResolver<TImplementation>()
    {
        Feature.RouteResolver.Clear();

        IEnumerable<ServiceDescriptor> descriptors = [..PayloadHelper.Singleton<IRouteResolver<TIdentifier, TEntity, TRequest>, TImplementation>(),];

        Feature.RouteResolver.AddRange(descriptors);

        return this;
    }

    SignalRServerFeatureBuilder<THub, TTag, TIdentifier, TEntity, TRequest>
        IAccessValidationServiceRegisterer<THub, TTag, TIdentifier, TEntity, TRequest>.SetAccessValidationService<TImplementation>()
    {
        Feature.AccessValidator.Clear();

        IEnumerable<ServiceDescriptor> descriptors = [..PayloadHelper.Service<ISignalRAccessValidator<TRequest>, TImplementation>(ServiceLifetime.Scoped),];

        Feature.AccessValidator.AddRange(descriptors);

        return this;
    }

    public SignalRServerFeatureBuilder<THub, TTag, TIdentifier, TEntity, TRequest> SetSignalRSink<TImplementation>()
    where TImplementation : class, ISignalRSink<TIdentifier, TEntity>
    {
        Feature.Sink.Clear();

        IEnumerable<ServiceDescriptor> descriptors = [..PayloadHelper.Singleton<ISignalRSink<TIdentifier, TEntity>, TImplementation>(),];

        Feature.Sink.AddRange(descriptors);

        return this;
    }
}

public interface IGroupRoutingResolverRegisterer<THub, TTag, TIdentifier, TEntity, TRequest>
where TEntity : class, IEntity<TIdentifier>
where TRequest : ISignalRSubscribeRequest
where THub : HubBase
{
    public IAccessValidationServiceRegisterer<THub, TTag, TIdentifier, TEntity, TRequest> SetGroupResolver<TRouter>()
    where TRouter : class, IRouteResolver<TIdentifier, TEntity, TRequest>;
}

public interface IAccessValidationServiceRegisterer<THub, TTag, TIdentifier, TEntity, TRequest>
where TEntity : class, IEntity<TIdentifier>
where TRequest : ISignalRSubscribeRequest
where THub : HubBase
{
    public SignalRServerFeatureBuilder<THub, TTag, TIdentifier, TEntity, TRequest> SetAccessValidationService<THubService>()
    where THubService : class, ISignalRAccessValidator<TRequest>;
}
