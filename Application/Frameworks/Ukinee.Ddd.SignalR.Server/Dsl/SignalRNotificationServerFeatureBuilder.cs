using System.Runtime.CompilerServices;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.EventBuses.Events;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.DependencyInjection.Extensions;
using Ukinee.Ddd.SignalR.Server.Contracts;
using Ukinee.Ddd.SignalR.Server.Services;

namespace Ukinee.Ddd.SignalR.Server.Dsl;

public class SignalRNotificationServerConstants
{
    public const string GroupResolver = "GroupResolver";
    public const string SubscriptionRequestHandler = "SubscriptionRequestHandler";
    public const string Sink = "Sink";
    public const string DomainEventToSinkAdapters = "DomainEventToSinkAdapters";

    public static string SubscriptionRequestFeature<TPayload>()
    {
        return $"{SubscriptionRequestHandler}.{typeof(TPayload).Name}";
    }
}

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
            string? methodName,
            string filePath,
            int lineNumber
        )
    {
        methodName ??= nameof(IGroupRoutingResolverRegisterer<,,,>.SetGroupResolver);   
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);

        var feature = FeatureAggregate.GetOrCreate(SignalRNotificationServerConstants.GroupResolver, declarationPlace);

        feature.AddService<TImplementation, IEntityRouteResolver<TIdentifier, TEntity>>(declarationPlace, ServiceLifetime);

        return this;
    }

    SignalRNotificationServerFeatureBuilder<THub, TTag, TIdentifier, TEntity> ISinkRegisterer<THub, TTag, TIdentifier, TEntity>.SetSignalRSink<TImplementation>(
        string? methodName,
        string filePath,
        int lineNumber
    )
    {
        methodName ??= nameof(ISinkRegisterer<,,,>.SetSignalRSink);   
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);

        var feature = FeatureAggregate.GetOrCreate(SignalRNotificationServerConstants.Sink, declarationPlace);

        feature.AddService<TImplementation, ISignalRSink<TIdentifier, TEntity>>(declarationPlace, ServiceLifetime);

        return this;
    }

    internal SignalRNotificationServerFeatureBuilder<THub, TTag, TIdentifier, TEntity> AddHandler<TImplementation>(
        string? methodName = null, 
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    
    )
    where TImplementation : class,
    INotificationHandler<CreatedDomainEvent<TIdentifier, TEntity>>,
    INotificationHandler<UpdatedDomainEvent<TIdentifier, TEntity>>,
    INotificationHandler<DeletedDomainEvent<TIdentifier, TEntity>>
    {
        methodName ??= nameof(AddHandler);   
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);

        var adaptersFeature = FeatureAggregate.GetOrCreate(SignalRNotificationServerConstants.DomainEventToSinkAdapters, declarationPlace);

        adaptersFeature.AddService<
            TImplementation,
            INotificationHandler<CreatedDomainEvent<TIdentifier, TEntity>>,
            INotificationHandler<UpdatedDomainEvent<TIdentifier, TEntity>>,
            INotificationHandler<DeletedDomainEvent<TIdentifier, TEntity>>
        >(declarationPlace, ServiceLifetime);

        return this;
    }

    public SignalRNotificationServerFeatureBuilder<THub, TTag, TIdentifier, TEntity> AddSubscriptionRequest<TRequest, TValidator, TRouteHandler>(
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

        var feature = FeatureAggregate.GetOrCreate(SignalRNotificationServerConstants.SubscriptionRequestFeature<TRequest>(), declarationPlace);

        feature.AddService<HubService<TIdentifier, TEntity, TRequest>, IHubService<TIdentifier, TEntity, TRequest>>(declarationPlace, ServiceLifetime);
        feature.AddService<TValidator, ISignalRAccessValidator<TRequest>>(declarationPlace, ServiceLifetime);
        feature.AddService<TRouteHandler, IRequestRouteResolver<TIdentifier, TEntity, TRequest>>(declarationPlace, ServiceLifetime);

        return this;
    }
}

public interface IGroupRoutingResolverRegisterer<THub, TTag, TIdentifier, TEntity>
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
where THub : HubBase
{
    public ISinkRegisterer<THub, TTag, TIdentifier, TEntity> SetGroupResolver<TRouter>(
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
        string? methodName = null, 
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    
    )
    where TImplementation : class, ISignalRSink<TIdentifier, TEntity>;
}
