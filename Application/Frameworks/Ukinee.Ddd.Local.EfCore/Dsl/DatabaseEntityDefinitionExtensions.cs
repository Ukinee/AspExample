using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Dsl;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.UseCases;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.Local.Dsl;
using Ukinee.Ddd.Local.EfCore.Contracts;
using Ukinee.Ddd.Local.EfCore.Features;
using Ukinee.Ddd.Local.EfCore.Repositories;
using Ukinee.Ddd.Local.UseCases;
using Ukinee.Ddd.Local.UseCaseServices;

namespace Ukinee.Ddd.Local.EfCore.Dsl;

public class HardDeletionDddBuilderProxy<TTag, TIdentifier, TEntity>(HardDeletionDatabaseEntityDefinition<TTag, TIdentifier, TEntity> definition)
where TIdentifier : struct, IEquatable<TIdentifier>
where TEntity : class, IEntity<TIdentifier>
{
    public HardDeletionDatabaseEntityDefinition<TTag, TIdentifier, TEntity> Register(
        Func<ITrackedDddIdentifierAccessValidatorBuilder<TTag, TIdentifier, TEntity, HardDeletionDatabaseEntityDefinition<TTag, TIdentifier, TEntity>>,
            TrackedDddBuilder<TTag, TIdentifier, TEntity, HardDeletionDatabaseEntityDefinition<TTag, TIdentifier, TEntity>>> dddConfigurator
    )
    {
        var feature = new DddDefinition<TIdentifier, TEntity>();

        var builder = new TrackedDddBuilder<TTag, TIdentifier, TEntity, HardDeletionDatabaseEntityDefinition<TTag, TIdentifier, TEntity>>(
            feature,
            ServiceLifetime.Scoped,
            false
        );

        builder.OverwriteRepository<DbService<TIdentifier, TEntity, TTag>>([]);
        builder.OverwriteDeltaEntityUpdater<TrackedEntityDeltaUpdater<TIdentifier, TEntity>, DeltaUpdateEntityUseCase<TIdentifier, TEntity>>();
        LocalProxyHelper.RegisterTrackedReaders(builder);

        builder.OverwriteEntityRemover<HardTrackedRemover<TIdentifier, TEntity>, RemoveEntityUseCase<TIdentifier, TEntity>>();

        builder.Feature.Extensions.Add(sc => sc.AddSingleton<IDatabaseFeature<TTag>, EntityDatabaseFeature<TIdentifier, TEntity, TTag>>());

        dddConfigurator?.Invoke(builder);
        definition.Features.Add(builder.Feature);

        return definition;
    }
}

public static class DatabaseEntityDefinitionExtensions
{
    extension<TTag, TIdentifier, TEntity>(HardDeletionDatabaseEntityDefinition<TTag, TIdentifier, TEntity> definition)
    where TIdentifier : struct, IEquatable<TIdentifier>
    where TEntity : class, IEntity<TIdentifier>
    {
        public HardDeletionDddBuilderProxy<TTag, TIdentifier, TEntity> Ddd => new HardDeletionDddBuilderProxy<TTag, TIdentifier, TEntity>(definition);

        public HardDeletionDatabaseEntityDefinition<TTag, TIdentifier, TEntity> WithServices(Action<IServiceCollection> action)
        {
            definition.Services.Add(action);

            return definition;
        }
    }
}
