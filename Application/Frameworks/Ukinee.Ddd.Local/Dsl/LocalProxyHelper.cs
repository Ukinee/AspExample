using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.EventBuses.Events;
using Ukinee.Ddd.Common.UseCases;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.Local.UseCaseServices;

namespace Ukinee.Ddd.Local.Dsl;

public static class LocalProxyHelper
{
    public static void RegisterLocalNotificationHandler<TIdentifier, TEntity, THandler>(IServiceCollection serviceCollection)
    where TEntity : class, IEntity<TIdentifier>
    where TIdentifier : struct, IEquatable<TIdentifier>
    where THandler : class,
    INotificationHandler<CreatedDomainEvent<TIdentifier, TEntity>>,
    INotificationHandler<UpdatedDomainEvent<TIdentifier, TEntity>>,
    INotificationHandler<DeletedDomainEvent<TIdentifier, TEntity>>
    {
        serviceCollection.AddSingleton<INotificationHandler<CreatedDomainEvent<TIdentifier, TEntity>>, THandler>();
        serviceCollection.AddSingleton<INotificationHandler<UpdatedDomainEvent<TIdentifier, TEntity>>, THandler>();
        serviceCollection.AddSingleton<INotificationHandler<DeletedDomainEvent<TIdentifier, TEntity>>, THandler>();
    }

    public static void RegisterTrackedReaders<TTag, TIdentifier, TEntity, TDefinition>(TrackedDddBuilder<TTag, TIdentifier, TEntity, TDefinition> builder)
    where TEntity : class, IEntity<TIdentifier>
    where TIdentifier : struct, IEquatable<TIdentifier>
    where TDefinition : EntityDefinition<TTag, TIdentifier, TEntity>
    {
        builder.OverwriteEntityReader<TrackedReader<TIdentifier, TEntity>, GetEntityUseCase<TIdentifier, TEntity>>();
        builder.OverwriteIdentifierReader<TrackedReader<TIdentifier, TEntity>, GetEntityUseCase<TIdentifier, TEntity>>();
        builder.OverwriteSpecificationReader<TrackedReader<TIdentifier, TEntity>>();
        builder.OverwriteTrackedReader<TrackedReader<TIdentifier, TEntity>>();
    }
}
