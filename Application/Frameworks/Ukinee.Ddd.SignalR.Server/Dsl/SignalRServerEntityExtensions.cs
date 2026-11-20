using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.EntityFeatures.Contracts;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.SignalR.Server.Contracts;
using Ukinee.Ddd.SignalR.Server.Dsl;
using Ukinee.Ddd.SignalR.Server.Services;

// ReSharper disable once CheckNamespace
namespace Ukinee.AspNetCore.ModuleRegisterer.Refactor.EntityFeatures;

public class SignalRServerBuilderProxy<TTag, TIdentifier, TEntity, TDefinition>(TDefinition definition)
where TEntity : class, IEntity<TIdentifier>
where TDefinition : EntityDefinition<TTag, TIdentifier, TEntity>
where TIdentifier : notnull
{
    public EntityDefinition<TTag, TIdentifier, TEntity> Register<THub, TRequest>(
        Func<IGroupRoutingResolverRegisterer<THub, TTag, TIdentifier, TEntity, TRequest>,
            SignalRServerFeatureBuilder<THub, TTag, TIdentifier, TEntity, TRequest>> factory
    )
    where TRequest : ISignalRSubscribeRequest
    where THub : HubBase
    {
        var feature = new SignalRServerDefinition<THub>();

        var builder = new SignalRServerFeatureBuilder<THub, TTag, TIdentifier, TEntity, TRequest>(feature);
        builder.WithRealTimeSink();

        factory.Invoke(builder);
        definition.Features.Add(builder.Feature);

        return definition;
    }
}

public static class SignalRServerEntityExtensions
{
    //todo: uncomment whenever CS9295 is fixed in this context or write code generator

    // extension<TTag, TIdentifier, TEntity, TDefinition>(TDefinition definition)
    // where TIdentifier : struct, IEquatable<TIdentifier>
    // where TEntity : class, IEntity<TIdentifier>
    // where TDefinition : ModuleDefinition<TTag>.EntityDefinition<TIdentifier, TEntity>
    // {
    //     public SignalRBuilderProxy<TTag, TIdentifier, TEntity, TDefinition> SignalR =>
    //         new SignalRBuilderProxy<TTag, TIdentifier, TEntity, TDefinition>(definition);
    // }

    extension<TTag, TIdentifier, TEntity>(InMemoryEntityDefinition<TTag, TIdentifier, TEntity> definition)
    where TIdentifier : struct, IEquatable<TIdentifier>
    where TEntity : class, IEntity<TIdentifier>
    {
        public SignalRServerBuilderProxy<TTag, TIdentifier, TEntity, InMemoryEntityDefinition<TTag, TIdentifier, TEntity>> SignalRServer =>
            new SignalRServerBuilderProxy<TTag, TIdentifier, TEntity, InMemoryEntityDefinition<TTag, TIdentifier, TEntity>>(definition);
    }

    extension<TTag, TIdentifier, TEntity>(HardDeletionDatabaseEntityDefinition<TTag, TIdentifier, TEntity> definition)
    where TIdentifier : struct, IEquatable<TIdentifier>
    where TEntity : class, IEntity<TIdentifier>
    {
        public SignalRServerBuilderProxy<TTag, TIdentifier, TEntity, HardDeletionDatabaseEntityDefinition<TTag, TIdentifier, TEntity>> SignalRServer =>
            new SignalRServerBuilderProxy<TTag, TIdentifier, TEntity, HardDeletionDatabaseEntityDefinition<TTag, TIdentifier, TEntity>>(definition);
    }

    extension<TTag, TIdentifier, TEntity>(SoftDeletionDatabaseEntityDefinition<TTag, TIdentifier, TEntity> definition)
    where TIdentifier : struct, IEquatable<TIdentifier>
    where TEntity : class, IEntity<TIdentifier>, IEntityWithSoftDelete<TEntity>
    {
        public SignalRServerBuilderProxy<TTag, TIdentifier, TEntity, SoftDeletionDatabaseEntityDefinition<TTag, TIdentifier, TEntity>> SignalRServer =>
            new SignalRServerBuilderProxy<TTag, TIdentifier, TEntity, SoftDeletionDatabaseEntityDefinition<TTag, TIdentifier, TEntity>>(definition);
    }
}
