using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.EventBuses.Events;
using Ukinee.Ddd.Common.UseCases;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.Common.Storage.UseCaseServices;

namespace Ukinee.Ddd.Common.Storage.Dsl;

public static class LocalProxyHelper
{
    // public static void RegisterLocalNotificationHandler<TIdentifier, TEntity, THandler>(IServiceCollection serviceCollection)
    // where TEntity : class, IEntity<TIdentifier>
    // where TIdentifier : struct, IEquatable<TIdentifier>
    // where THandler : class,
    // INotificationHandler<CreatedDomainEvent<TIdentifier, TEntity>>,
    // INotificationHandler<UpdatedDomainEvent<TIdentifier, TEntity>>,
    // INotificationHandler<DeletedDomainEvent<TIdentifier, TEntity>>
    // {
    //     serviceCollection.AddSingleton<INotificationHandler<CreatedDomainEvent<TIdentifier, TEntity>>, THandler>();
    //     serviceCollection.AddSingleton<INotificationHandler<UpdatedDomainEvent<TIdentifier, TEntity>>, THandler>();
    //     serviceCollection.AddSingleton<INotificationHandler<DeletedDomainEvent<TIdentifier, TEntity>>, THandler>();
    // }
    //
    // public static void RegisterTrackedReaders<TTag, TIdentifier, TEntity, TDefinition>(TrackedDddBuilder<TTag, TIdentifier, TEntity, TDefinition> builder)
    // where TEntity : class, IEntity<TIdentifier>
    // where TIdentifier : struct, IEquatable<TIdentifier>
    // where TDefinition : EntityDefinition<TTag, TIdentifier, TEntity>
    // {
    //     builder.OverwriteEntityReader<LocalReader<TIdentifier, TEntity>, GetEntityUseCase<TIdentifier, TEntity>>();
    //     builder.OverwriteIdentifierReader<LocalReader<TIdentifier, TEntity>, GetEntityUseCase<TIdentifier, TEntity>>();
    //     builder.OverwriteSpecificationReader<LocalReader<TIdentifier, TEntity>>();
    //     builder.OverwriteTrackedReader<LocalReader<TIdentifier, TEntity>>();
    // }
}
