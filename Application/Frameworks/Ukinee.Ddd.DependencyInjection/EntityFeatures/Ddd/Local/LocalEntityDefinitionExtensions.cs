using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.EntityFeatures.Contracts;
using Ukinee.Ddd.Common.UseCases;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.DependencyInjection.EntityFeatures.Ddd.Common;
using Ukinee.Ddd.External.Contracts;
using Ukinee.Ddd.Local.EfCore.Contracts;
using Ukinee.Ddd.Local.EfCore.Features;
using Ukinee.Ddd.Local.EfCore.Repositories;
using Ukinee.Infrastructure.Ddd.Common.Entities;
using Ukinee.Infrastructure.Ddd.Common.EntityFeatures.Contracts;
using Ukinee.Infrastructure.Ddd.Common.UseCases;
using Ukinee.Ddd.Local.InMemory.Repositories;
using Ukinee.Ddd.Local.InMemory.Repositories.Transacted;
using Ukinee.Ddd.Local.UseCases;
using Ukinee.Ddd.Local.UseCaseServices;

namespace Ukinee.Ddd.DependencyInjection.EntityFeatures.Ddd.Local;

file class ProxyHelper
{
    public static void RegisterTrackedReaders<TTag, TIdentifier, TEntity>(DddBuilder<TTag, TIdentifier, TEntity> builder, ServiceLifetime serviceLifetime)
    where TEntity : class, IEntity<TIdentifier>
    where TIdentifier : struct, IEquatable<TIdentifier>
    {
        builder.SetEntityReader<TrackedReader<TIdentifier, TEntity>, GetEntityUseCase<TIdentifier, TEntity>>(serviceLifetime);
        builder.SetIdentifierReader<TrackedReader<TIdentifier, TEntity>, GetEntityUseCase<TIdentifier, TEntity>>(serviceLifetime);
        builder.SetSpecificationReader<TrackedReader<TIdentifier, TEntity>>(serviceLifetime);
        builder.SetTrackedReader<TrackedReader<TIdentifier, TEntity>>(serviceLifetime);
    }
}

public class InMemoryDddBuilderProxy<TTag, TIdentifier, TEntity>(ModuleDefinition<TTag>.InMemoryEntityDefinition<TIdentifier, TEntity> definition)
where TIdentifier : struct, IEquatable<TIdentifier>
where TEntity : class, IEntity<TIdentifier>
{
    public ModuleDefinition<TTag>.InMemoryEntityDefinition<TIdentifier, TEntity> RegisterAsInMemoryState(
        Func<ITrackedDddIdentifierAccessValidatorBuilder<TTag, TIdentifier, TEntity, ModuleDefinition<TTag>.InMemoryEntityDefinition<TIdentifier, TEntity>>,
            TrackedDddBuilder<TTag, TIdentifier, TEntity, ModuleDefinition<TTag>.InMemoryEntityDefinition<TIdentifier, TEntity>>> dddConfigurator
    )
    {
        var serviceLifetime = ServiceLifetime.Scoped;
        var throwOnTransaction = true;

        var feature = DddFeature<TIdentifier, TEntity>.Empty;
        var builder = new DddBuilder<TTag, TIdentifier, TEntity>(feature);

        builder.SetRepository<InMemoryRepository<TIdentifier, TEntity>>(ServiceLifetime.Singleton);

        ProxyHelper.RegisterTrackedReaders(builder, serviceLifetime);

        builder.SetDeltaEntityUpdater<TrackedEntityDeltaUpdater<TIdentifier, TEntity>, DeltaUpdateEntityUseCase<TIdentifier, TEntity>>(
            serviceLifetime,
            throwOnTransaction
        );

        builder.SetEntityRemover<HardTrackedRemover<TIdentifier, TEntity>, RemoveEntityUseCase<TIdentifier, TEntity>>(serviceLifetime, throwOnTransaction);

        var tackedBuilder = new TrackedDddBuilder<TTag, TIdentifier, TEntity, ModuleDefinition<TTag>.InMemoryEntityDefinition<TIdentifier, TEntity>>(
            definition,
            builder,
            serviceLifetime,
            throwOnTransaction
        );

        dddConfigurator?.Invoke(tackedBuilder);
        definition.Features.Add(tackedBuilder.Feature);

        return definition;
    }

    public ModuleDefinition<TTag>.InMemoryEntityDefinition<TIdentifier, TEntity> RegisterAsTransactedInMemoryState(
        Func<ITrackedDddIdentifierAccessValidatorBuilder<TTag, TIdentifier, TEntity, ModuleDefinition<TTag>.InMemoryEntityDefinition<TIdentifier, TEntity>>,
            TrackedDddBuilder<TTag, TIdentifier, TEntity, ModuleDefinition<TTag>.InMemoryEntityDefinition<TIdentifier, TEntity>>> dddConfigurator
    )
    {
        var serviceLifetime = ServiceLifetime.Scoped;
        var throwOnTransaction = false;

        var feature = DddFeature<TIdentifier, TEntity>.Empty;
        var builder = new DddBuilder<TTag, TIdentifier, TEntity>(feature);

        var store = ServiceDescriptor.Singleton<InMemoryStore<TIdentifier, TEntity>, InMemoryStore<TIdentifier, TEntity>>();

        builder.SetRepository<TransactedInMemoryRepository<TTag, TIdentifier, TEntity>>(ServiceLifetime.Scoped, store);

        ProxyHelper.RegisterTrackedReaders(builder, serviceLifetime);

        builder.SetDeltaEntityUpdater<TrackedEntityDeltaUpdater<TIdentifier, TEntity>, DeltaUpdateEntityUseCase<TIdentifier, TEntity>>(
            serviceLifetime,
            throwOnTransaction
        );

        builder.SetEntityRemover<HardTrackedRemover<TIdentifier, TEntity>, RemoveEntityUseCase<TIdentifier, TEntity>>(serviceLifetime, throwOnTransaction);

        var tackedBuilder = new TrackedDddBuilder<TTag, TIdentifier, TEntity, ModuleDefinition<TTag>.InMemoryEntityDefinition<TIdentifier, TEntity>>(
            definition,
            builder,
            serviceLifetime,
            throwOnTransaction
        );

        dddConfigurator?.Invoke(tackedBuilder);
        definition.Features.Add(tackedBuilder.Feature);

        return definition;
    }

    public ModuleDefinition<TTag>.InMemoryEntityDefinition<TIdentifier, TEntity> RegisterWithLocalStaticDataSource<TWeight, TDataSource>(
        Func<ITrackedDddIdentifierAccessValidatorBuilder<TTag, TIdentifier, TEntity, ModuleDefinition<TTag>.InMemoryEntityDefinition<TIdentifier, TEntity>>,
            TrackedDddBuilder<TTag, TIdentifier, TEntity, ModuleDefinition<TTag>.InMemoryEntityDefinition<TIdentifier, TEntity>>> dddConfigurator
    )
    where TWeight : ISyncOrderByWeight, allows ref struct
    where TDataSource : class, ISynchronizationDataSource<TEntity>
    {
        var serviceLifetime = ServiceLifetime.Scoped;
        var throwOnTransaction = true;

        var feature = DddFeature<TIdentifier, TEntity>.Empty;
        var builder = new DddBuilder<TTag, TIdentifier, TEntity>(feature);

        builder.SetRepository<InMemoryRepository<TIdentifier, TEntity>>(ServiceLifetime.Singleton);
        ProxyHelper.RegisterTrackedReaders(builder, serviceLifetime);

        var tackedBuilder = new TrackedDddBuilder<TTag, TIdentifier, TEntity, ModuleDefinition<TTag>.InMemoryEntityDefinition<TIdentifier, TEntity>>(
            definition,
            builder,
            serviceLifetime,
            throwOnTransaction
        );

        dddConfigurator?.Invoke(tackedBuilder);
        definition.Features.Add(tackedBuilder.Feature);

        definition.Services.Add(CommonProxyHelper.RegisterStartupSynchronization<TIdentifier, TEntity, TWeight, TDataSource>);

        return definition;
    }
}

public class HardDeletionDddBuilderProxy<TTag, TIdentifier, TEntity>(ModuleDefinition<TTag>.HardDeletionDatabaseEntityDefinition<TIdentifier, TEntity> definition)
where TIdentifier : struct, IEquatable<TIdentifier>
where TEntity : class, IEntity<TIdentifier>
{
    public ModuleDefinition<TTag>.HardDeletionDatabaseEntityDefinition<TIdentifier, TEntity> Register(
        Func<ITrackedDddIdentifierAccessValidatorBuilder<TTag, TIdentifier, TEntity, ModuleDefinition<TTag>.HardDeletionDatabaseEntityDefinition<TIdentifier, TEntity>>,
            TrackedDddBuilder<TTag, TIdentifier, TEntity, ModuleDefinition<TTag>.HardDeletionDatabaseEntityDefinition<TIdentifier, TEntity>>> dddConfigurator
    )
    {
        var serviceLifetime = ServiceLifetime.Scoped;
        var throwOnTransaction = false;

        var feature = DddFeature<TIdentifier, TEntity>.Empty;
        var builder = new DddBuilder<TTag, TIdentifier, TEntity>(feature);

        builder.SetRepository<DbService<TIdentifier, TEntity, TTag>>(serviceLifetime);
        ProxyHelper.RegisterTrackedReaders(builder, serviceLifetime);

        builder.SetDeltaEntityUpdater<TrackedEntityDeltaUpdater<TIdentifier, TEntity>, DeltaUpdateEntityUseCase<TIdentifier, TEntity>>(
            serviceLifetime,
            throwOnTransaction
        );

        builder.Feature.Extensions.Add(sc => sc.AddSingleton<IDatabaseFeature<TTag>, EntityDatabaseFeature<TIdentifier, TEntity, TTag>>());

        builder.SetEntityRemover<HardTrackedRemover<TIdentifier, TEntity>, RemoveEntityUseCase<TIdentifier, TEntity>>(serviceLifetime, throwOnTransaction);

        var tackedBuilder = new TrackedDddBuilder<TTag, TIdentifier, TEntity, ModuleDefinition<TTag>.HardDeletionDatabaseEntityDefinition<TIdentifier, TEntity>>(
            definition,
            builder,
            serviceLifetime,
            throwOnTransaction
        );

        dddConfigurator?.Invoke(tackedBuilder);
        definition.Features.Add(tackedBuilder.Feature);

        return definition;
    }
}

public class DeletableDddBuilderProxy<TTag, TIdentifier, TEntity>(ModuleDefinition<TTag>.SoftDeletionDatabaseEntityDefinition<TIdentifier, TEntity> definition)
where TIdentifier : struct, IEquatable<TIdentifier>
where TEntity : class, IEntity<TIdentifier>, IEntityWithSoftDelete<TEntity>
{
    public ModuleDefinition<TTag>.SoftDeletionDatabaseEntityDefinition<TIdentifier, TEntity> Register(
        Func<ITrackedDddIdentifierAccessValidatorBuilder<TTag, TIdentifier, TEntity, ModuleDefinition<TTag>.SoftDeletionDatabaseEntityDefinition<TIdentifier, TEntity>>,
            TrackedDddBuilder<TTag, TIdentifier, TEntity, ModuleDefinition<TTag>.SoftDeletionDatabaseEntityDefinition<TIdentifier, TEntity>>> dddConfigurator
    )
    {
        var serviceLifetime = ServiceLifetime.Scoped;
        var throwOnTransaction = false;

        var feature = DddFeature<TIdentifier, TEntity>.Empty;
        var builder = new DddBuilder<TTag, TIdentifier, TEntity>(feature);

        builder.SetRepository<DbService<TIdentifier, TEntity, TTag>>(serviceLifetime);
        builder.SetEntityReader<TrackedReader<TIdentifier, TEntity>, GetEntityUseCase<TIdentifier, TEntity>>(serviceLifetime);
        builder.SetIdentifierReader<TrackedReader<TIdentifier, TEntity>, GetEntityUseCase<TIdentifier, TEntity>>(serviceLifetime);
        builder.SetSpecificationReader<TrackedReader<TIdentifier, TEntity>>(serviceLifetime);

        builder.SetDeltaEntityUpdater<TrackedEntityDeltaUpdater<TIdentifier, TEntity>, DeltaUpdateEntityUseCase<TIdentifier, TEntity>>(
            serviceLifetime,
            throwOnTransaction
        );

        builder.SetEntityRemover<DeletableTrackedRemover<TIdentifier, TEntity>, RemoveEntityUseCase<TIdentifier, TEntity>>(serviceLifetime, throwOnTransaction);

        builder.Feature.Extensions.Add(sc => sc.AddSingleton<IDatabaseFeature<TTag>, EntityDatabaseFeature<TIdentifier, TEntity, TTag>>());

        var tackedBuilder = new TrackedDddBuilder<TTag, TIdentifier, TEntity, ModuleDefinition<TTag>.SoftDeletionDatabaseEntityDefinition<TIdentifier, TEntity>>(
            definition,
            builder,
            serviceLifetime,
            throwOnTransaction
        );

        dddConfigurator?.Invoke(tackedBuilder);
        definition.Features.Add(tackedBuilder.Feature);

        return definition;
    }
}

public static class LocalEntityDefinitionExtensions
{
    extension<TTag, TIdentifier, TEntity>(ModuleDefinition<TTag>.InMemoryEntityDefinition<TIdentifier, TEntity> definition)
    where TIdentifier : struct, IEquatable<TIdentifier>
    where TEntity : class, IEntity<TIdentifier>
    {
        public InMemoryDddBuilderProxy<TTag, TIdentifier, TEntity> Ddd => new InMemoryDddBuilderProxy<TTag, TIdentifier, TEntity>(definition);
    }

    extension<TTag, TIdentifier, TEntity>(ModuleDefinition<TTag>.HardDeletionDatabaseEntityDefinition<TIdentifier, TEntity> definition)
    where TIdentifier : struct, IEquatable<TIdentifier>
    where TEntity : class, IEntity<TIdentifier>
    {
        public HardDeletionDddBuilderProxy<TTag, TIdentifier, TEntity> Ddd => new HardDeletionDddBuilderProxy<TTag, TIdentifier, TEntity>(definition);
    }

    extension<TTag, TIdentifier, TEntity>(ModuleDefinition<TTag>.SoftDeletionDatabaseEntityDefinition<TIdentifier, TEntity> definition)
    where TIdentifier : struct, IEquatable<TIdentifier>
    where TEntity : class, IEntity<TIdentifier>, IEntityWithSoftDelete<TEntity>
    {
        public DeletableDddBuilderProxy<TTag, TIdentifier, TEntity> Ddd => new DeletableDddBuilderProxy<TTag, TIdentifier, TEntity>(definition);
    }
}
