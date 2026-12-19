using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Dsl;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.EventBus.Contracts;
using Ukinee.Ddd.Common.EventBuses.Events;
using Ukinee.Ddd.Common.SignalR;
using Ukinee.Ddd.Server.SignalR.Contracts;
using Ukinee.Ddd.Server.SignalR.Services;
using Ukinee.Dsl.Core.Declarations;
using Ukinee.Dsl.Core.Extensions;
using Ukinee.Dsl.Core.ServiceDefinitions;

namespace Ukinee.Ddd.Server.SignalR.Dsl;

public class SignalRNotificationServerFeatureBuilder<THub, TTag, TIdentifier, TEntity> :
    IGroupRoutingResolverRegisterer<THub, TTag, TIdentifier, TEntity>,
    ISinkRegisterer<THub, TTag, TIdentifier, TEntity>
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
where THub : HubBase
{
    public ServiceLifetime ServiceLifetime { get; }
    public SignalRNotificationServerDefinition<THub> FeatureAggregate { get; }

    public SignalRNotificationServerFeatureBuilder(SignalRNotificationServerDefinition<THub> featureAggregate, ServiceLifetime serviceLifetime)
    {
        ServiceLifetime = serviceLifetime;
        FeatureAggregate = featureAggregate;
    }

    ISinkRegisterer<THub, TTag, TIdentifier, TEntity>
        IGroupRoutingResolverRegisterer<THub, TTag, TIdentifier, TEntity>.SetGroupResolver<TImplementation>(
            Action<ServiceFeatureDefinition>? extensions,
            string? methodName,
            string filePath,
            int lineNumber
        )
    {
        methodName ??= nameof(IGroupRoutingResolverRegisterer<,,,>.SetGroupResolver);
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        var featureInformation = new FeatureInformation(DslConstants.Core.Storage.SignalR.Feature);
        var declarationContext = new DeclarationContext(declarationPlace, featureInformation);

        var feature = FeatureAggregate.GetOrCreate(DslConstants.Core.Storage.SignalR.GroupResolver, declarationContext);

        feature.AddService<TImplementation, IEntityRouteResolver<TIdentifier, TEntity>>(declarationContext, ServiceLifetime);
        extensions?.Invoke(feature);

        return this;
    }

    SignalRNotificationServerFeatureBuilder<THub, TTag, TIdentifier, TEntity> ISinkRegisterer<THub, TTag, TIdentifier, TEntity>
        .SetSignalRSink<TImplementation>(
            Action<ServiceFeatureDefinition>? extensions,
            string? methodName,
            string filePath,
            int lineNumber
        )
    {
        methodName ??= nameof(ISinkRegisterer<,,,>.SetSignalRSink);
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        var featureInformation = new FeatureInformation(DslConstants.Core.Storage.SignalR.Feature);
        var declarationContext = new DeclarationContext(declarationPlace, featureInformation);

        var feature = FeatureAggregate.GetOrCreate(DslConstants.Core.Storage.SignalR.Sink, declarationContext);

        feature.AddService<TImplementation, ISignalRSink<TIdentifier, TEntity>>(declarationContext, ServiceLifetime);
        extensions?.Invoke(feature);

        return this;
    }

    internal SignalRNotificationServerFeatureBuilder<THub, TTag, TIdentifier, TEntity> AddHandler<TImplementation>(
        Action<ServiceFeatureDefinition>? extensions = null,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TImplementation : class,
    IDomainEventHandler<CreatedDomainEvent<TIdentifier, TEntity>>,
    IDomainEventHandler<UpdatedDomainEvent<TIdentifier, TEntity>>,
    IDomainEventHandler<DeletedDomainEvent<TIdentifier, TEntity>>
    {
        methodName ??= nameof(AddHandler);
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        var featureInformation = new FeatureInformation(DslConstants.Core.Storage.SignalR.Feature);
        var declarationContext = new DeclarationContext(declarationPlace, featureInformation);

        var adaptersFeature = FeatureAggregate.GetOrCreate(DslConstants.Core.Storage.SignalR.DomainEventToSinkAdapters, declarationContext);

        adaptersFeature.AddService<
            TImplementation,
            IDomainEventHandler<CreatedDomainEvent<TIdentifier, TEntity>>,
            IDomainEventHandler<UpdatedDomainEvent<TIdentifier, TEntity>>,
            IDomainEventHandler<DeletedDomainEvent<TIdentifier, TEntity>>
        >(declarationContext, ServiceLifetime);

        extensions?.Invoke(adaptersFeature);

        return this;
    }

    public SignalRNotificationServerFeatureBuilder<THub, TTag, TIdentifier, TEntity> AddSubscriptionRequest<TRequest, TValidator, TRouteHandler>(
        Action<ServiceFeatureDefinition>? extensions = null,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TValidator : class, ISignalRAccessValidator<TRequest>
    where TRouteHandler : class, IRequestRouteResolver<TIdentifier, TEntity, TRequest>
    where TRequest : ISignalRSubscribeRequest
    {
        methodName ??= nameof(AddSubscriptionRequest);
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        var featureInformation = new FeatureInformation(DslConstants.Core.Storage.SignalR.Feature);
        var declarationContext = new DeclarationContext(declarationPlace, featureInformation);

        var feature = FeatureAggregate.GetOrCreate(DslConstants.Core.Storage.SignalR.SubscriptionRequestFeature<TRequest>(), declarationContext);

        feature.AddService<HubService<TIdentifier, TEntity, TRequest>, IHubService<TIdentifier, TEntity, TRequest>>(declarationContext, ServiceLifetime);
        feature.AddService<TValidator, ISignalRAccessValidator<TRequest>>(declarationContext, ServiceLifetime);
        feature.AddService<TRouteHandler, IRequestRouteResolver<TIdentifier, TEntity, TRequest>>(declarationContext, ServiceLifetime);

        extensions?.Invoke(feature);

        return this;
    }
}

public interface IGroupRoutingResolverRegisterer<THub, TTag, TIdentifier, TEntity>
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
where THub : HubBase
{
    public ISinkRegisterer<THub, TTag, TIdentifier, TEntity> SetGroupResolver<TRouter>(
        Action<ServiceFeatureDefinition>? extensions = null,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TRouter : class, IEntityRouteResolver<TIdentifier, TEntity>;
}

public interface ISinkRegisterer<THub, TTag, TIdentifier, TEntity>
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
where THub : HubBase
{
    public SignalRNotificationServerFeatureBuilder<THub, TTag, TIdentifier, TEntity> SetSignalRSink<TImplementation>(
        Action<ServiceFeatureDefinition>? extensions = null,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TImplementation : class, ISignalRSink<TIdentifier, TEntity>;
}
