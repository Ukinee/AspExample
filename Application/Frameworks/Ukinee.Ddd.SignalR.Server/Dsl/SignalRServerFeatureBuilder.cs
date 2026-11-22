using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.EventBuses.Events;
using Ukinee.Ddd.DependencyInjection.Utils;
using Ukinee.Ddd.SignalR.Server.Contracts;
using Ukinee.Ddd.SignalR.Server.Services;

namespace Ukinee.Ddd.SignalR.Server.Dsl;

public class SignalRServerFeatureBuilder<THub, TTag, TIdentifier, TEntity> :
    IGroupRoutingResolverRegisterer<THub, TTag, TIdentifier, TEntity>
where TEntity : class, IEntity<TIdentifier>
where THub : HubBase
{
    internal readonly SignalRServerDefinition<THub> Feature;

    public SignalRServerFeatureBuilder(SignalRServerDefinition<THub> feature)
    {
        Feature = feature;

        Feature.AddServices(sc => sc
            .AddSingleton<INotificationHandler<CreatedDomainEvent<TIdentifier, TEntity>>, SignalRLocalDomainEventSinkAdapter<TIdentifier, TEntity>>()
        );

        Feature.AddServices(sc => sc
            .AddSingleton<INotificationHandler<UpdatedDomainEvent<TIdentifier, TEntity>>, SignalRLocalDomainEventSinkAdapter<TIdentifier, TEntity>>()
        );

        Feature.AddServices(sc => sc
            .AddSingleton<INotificationHandler<DeletedDomainEvent<TIdentifier, TEntity>>, SignalRLocalDomainEventSinkAdapter<TIdentifier, TEntity>>()
        );
    }

    SignalRServerFeatureBuilder<THub, TTag, TIdentifier, TEntity>
        IGroupRoutingResolverRegisterer<THub, TTag, TIdentifier, TEntity>.SetGroupResolver<TImplementation>()
    {
        IEnumerable<ServiceDescriptor> descriptors = [..PayloadHelper.Singleton<IEntityRouteResolver<TIdentifier, TEntity>, TImplementation>(),];

        Feature.RouteResolver.AddRange(descriptors);

        return this;
    }

    public SignalRServerFeatureBuilder<THub, TTag, TIdentifier, TEntity> SetSignalRSink<TImplementation>()
    where TImplementation : class, ISignalRSink<TIdentifier, TEntity>
    {
        Feature.Sink.Clear();

        IEnumerable<ServiceDescriptor> descriptors = [..PayloadHelper.Singleton<ISignalRSink<TIdentifier, TEntity>, TImplementation>(),];

        Feature.Sink.AddRange(descriptors);

        return this;
    }

    public SignalRServerFeatureBuilder<THub, TTag, TIdentifier, TEntity> AddSubscriptionRequest<TRequest, TValidator, TRouteHandler>()
    where TValidator : class, ISignalRAccessValidator<TRequest>
    where TRouteHandler : class, IRequestRouteResolver<TIdentifier, TEntity, TRequest>
    where TRequest : ISignalRSubscribeRequest
    {
        Feature.AddServices(sc => sc.AddSingleton<IHubService<TIdentifier, TEntity, TRequest>, HubService<TIdentifier, TEntity, TRequest>>());

        IEnumerable<ServiceDescriptor> validatorDescriptors = [
            ..PayloadHelper.Service<ISignalRAccessValidator<TRequest>,
                TValidator>(ServiceLifetime.Singleton),
        ];

        IEnumerable<ServiceDescriptor> routeResolverDescriptors = [
            ..PayloadHelper.Service<IRequestRouteResolver<TIdentifier, TEntity, TRequest>,
                TRouteHandler>(ServiceLifetime.Singleton),
        ];

        Feature.AccessValidator.AddRange(validatorDescriptors);
        Feature.RouteResolver.AddRange(routeResolverDescriptors);

        return this;
    }
}

public interface IGroupRoutingResolverRegisterer<THub, TTag, TIdentifier, TEntity>
where TEntity : class, IEntity<TIdentifier>
where THub : HubBase
{
    public SignalRServerFeatureBuilder<THub, TTag, TIdentifier, TEntity> SetGroupResolver<TRouter>()
    where TRouter : class, IEntityRouteResolver<TIdentifier, TEntity>;
}
