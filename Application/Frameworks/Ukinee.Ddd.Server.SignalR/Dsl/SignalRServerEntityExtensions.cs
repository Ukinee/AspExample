using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Dsl;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.EntityFeatures;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.Server.SignalR.Dsl;
using Ukinee.Ddd.Server.SignalR.Services;
using Ukinee.Dsl.Core.Declarations;

// ReSharper disable once CheckNamespace
namespace Ukinee.AspNetCore.ModuleRegisterer.Refactor.EntityFeatures;

public class SignalRNotificationServerBuilderProxy<TTag, TIdentifier, TEntity, TDefinition>(TDefinition definition)
where TEntity : class, IEntity<TIdentifier>
where TDefinition : LocalEntityModule<TTag, TIdentifier, TEntity>
where TIdentifier : struct, IEquatable<TIdentifier>
{
    public TDefinition Register<THub>(
        Func<IGroupRoutingResolverRegisterer<THub, TTag, TIdentifier, TEntity>, SignalRNotificationServerFeatureBuilder<THub, TTag, TIdentifier, TEntity>>
            notificationConfigurator,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where THub : HubBase
    {
        methodName ??= nameof(Register);
        var serviceLifetime = ServiceLifetime.Singleton;
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        var featureInformation = new FeatureInformation(DslConstants.Core.Storage.SignalR.Feature);
        var declarationContext = new DeclarationContext(declarationPlace, featureInformation);

        var feature = new SignalRNotificationServerDefinition<THub>(declarationContext, definition);
        definition.FeatureNodes.Add(feature);

        var builder = new SignalRNotificationServerFeatureBuilder<THub, TTag, TIdentifier, TEntity>(feature, serviceLifetime);
        builder.AddHandler<SignalRLocalDomainEventSinkAdapter<TIdentifier, TEntity>>(null, methodName, filePath, lineNumber);

        notificationConfigurator.Invoke(builder);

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

    extension<TTag, TIdentifier, TEntity>(InMemoryEntityModule<TTag, TIdentifier, TEntity> module)
    where TIdentifier : struct, IEquatable<TIdentifier>
    where TEntity : class, IEntity<TIdentifier>
    {
        public SignalRNotificationServerBuilderProxy<TTag, TIdentifier, TEntity, InMemoryEntityModule<TTag, TIdentifier, TEntity>> SignalRNotificationServer =>
            new SignalRNotificationServerBuilderProxy<TTag, TIdentifier, TEntity, InMemoryEntityModule<TTag, TIdentifier, TEntity>>(module);
    }

    extension<TTag, TIdentifier, TEntity>(HardDeletionDatabaseEntityModule<TTag, TIdentifier, TEntity> module)
    where TIdentifier : struct, IEquatable<TIdentifier>
    where TEntity : class, IEntity<TIdentifier>
    {
        public SignalRNotificationServerBuilderProxy<TTag, TIdentifier, TEntity, HardDeletionDatabaseEntityModule<TTag, TIdentifier, TEntity>>
            SignalRNotificationServer =>
            new SignalRNotificationServerBuilderProxy<TTag, TIdentifier, TEntity, HardDeletionDatabaseEntityModule<TTag, TIdentifier, TEntity>>(module);
    }

    extension<TTag, TIdentifier, TEntity>(SoftDeletionDatabaseEntityModule<TTag, TIdentifier, TEntity> module)
    where TIdentifier : struct, IEquatable<TIdentifier>
    where TEntity : class, IEntity<TIdentifier>, IEntityWithSoftDelete<TEntity>
    {
        public SignalRNotificationServerBuilderProxy<TTag, TIdentifier, TEntity, SoftDeletionDatabaseEntityModule<TTag, TIdentifier, TEntity>>
            SignalRNotificationServer =>
            new SignalRNotificationServerBuilderProxy<TTag, TIdentifier, TEntity, SoftDeletionDatabaseEntityModule<TTag, TIdentifier, TEntity>>(module);
    }
}
