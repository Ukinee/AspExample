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

public class SignalRServerFeatureBuilder<THub, TTag, TIdentifier, TEntity> :
    IGroupRoutingResolverRegisterer<THub, TTag, TIdentifier, TEntity>,
    ISinkRegisterer<THub, TTag, TIdentifier, TEntity>
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
where THub : HubBase
{
    public ServiceLifetime ServiceLifetime { get; }
    public SignalRServerDefinition<THub> FeatureAggregate { get; }

    public SignalRServerFeatureBuilder(SignalRServerDefinition<THub> featureAggregate, ServiceLifetime serviceLifetime)
    {
        ServiceLifetime = serviceLifetime;
        FeatureAggregate = featureAggregate;
    }

    ISinkRegisterer<THub, TTag, TIdentifier, TEntity>
        IGroupRoutingResolverRegisterer<THub, TTag, TIdentifier, TEntity>.SetGroupResolver<TImplementation>(
            string filePath,
            int lineNumber
        )
    {
        var declarationPlace = new DeclarationPlace(filePath, lineNumber);

        var feature = FeatureAggregate.GetOrCreate(SignalRNotificationServerConstants.GroupResolver, declarationPlace);

        feature.AddService<TImplementation, IEntityRouteResolver<TIdentifier, TEntity>>(declarationPlace, ServiceLifetime);

        return this;
    }

    SignalRServerFeatureBuilder<THub, TTag, TIdentifier, TEntity> ISinkRegisterer<THub, TTag, TIdentifier, TEntity>.SetSignalRSink<TImplementation>(
        string filePath,
        int lineNumber
    )
    {
        var declarationPlace = new DeclarationPlace(filePath, lineNumber);

        var feature = FeatureAggregate.GetOrCreate(SignalRNotificationServerConstants.Sink, declarationPlace);

        feature.AddService<TImplementation, ISignalRSink<TIdentifier, TEntity>>(declarationPlace, ServiceLifetime);

        return this;
    }

    internal SignalRServerFeatureBuilder<THub, TTag, TIdentifier, TEntity> AddHandler<TImplementation>(
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TImplementation : class,
    INotificationHandler<CreatedDomainEvent<TIdentifier, TEntity>>,
    INotificationHandler<UpdatedDomainEvent<TIdentifier, TEntity>>,
    INotificationHandler<DeletedDomainEvent<TIdentifier, TEntity>>
    {
        var declarationPlace = new DeclarationPlace(filePath, lineNumber);

        var adaptersFeature = FeatureAggregate.GetOrCreate(SignalRNotificationServerConstants.DomainEventToSinkAdapters, declarationPlace);

        adaptersFeature.AddService<
            TImplementation,
            INotificationHandler<CreatedDomainEvent<TIdentifier, TEntity>>,
            INotificationHandler<UpdatedDomainEvent<TIdentifier, TEntity>>,
            INotificationHandler<DeletedDomainEvent<TIdentifier, TEntity>>
        >(declarationPlace, ServiceLifetime);

        return this;
    }

    public SignalRServerFeatureBuilder<THub, TTag, TIdentifier, TEntity> AddSubscriptionRequest<TRequest, TValidator, TRouteHandler>(
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TValidator : class, ISignalRAccessValidator<TRequest>
    where TRouteHandler : class, IRequestRouteResolver<TIdentifier, TEntity, TRequest>
    where TRequest : ISignalRSubscribeRequest
    {
        var declarationPlace = new DeclarationPlace(filePath, lineNumber);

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
    public SignalRServerFeatureBuilder<THub, TTag, TIdentifier, TEntity> SetSignalRSink<TImplementation>(
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TImplementation : class, ISignalRSink<TIdentifier, TEntity>;
}
