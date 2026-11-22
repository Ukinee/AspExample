using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Dsl;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.UseCases;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.Local.Dsl;
using Ukinee.Ddd.Local.InMemory.Repositories;
using Ukinee.Ddd.Local.UseCases;
using Ukinee.Ddd.Local.UseCaseServices;

namespace Ukinee.Ddd.Local.InMemory.Dsl;

public class InMemoryDddBuilderProxy<TTag, TIdentifier, TEntity>(InMemoryEntityDefinition<TTag, TIdentifier, TEntity> definition)
where TIdentifier : struct, IEquatable<TIdentifier>
where TEntity : class, IEntity<TIdentifier>
{
    public InMemoryEntityDefinition<TTag, TIdentifier, TEntity> Definition => definition;

    public InMemoryEntityDefinition<TTag, TIdentifier, TEntity> RegisterAsInMemoryState(
        Func<ITrackedDddIdentifierAccessValidatorBuilder<TTag, TIdentifier, TEntity, InMemoryEntityDefinition<TTag, TIdentifier, TEntity>>,
            TrackedDddBuilder<TTag, TIdentifier, TEntity, InMemoryEntityDefinition<TTag, TIdentifier, TEntity>>> dddConfigurator
    )
    {
        var feature = new DddDefinition<TIdentifier, TEntity>();

        var builder = new TrackedDddBuilder<TTag, TIdentifier, TEntity, InMemoryEntityDefinition<TTag, TIdentifier, TEntity>>(
            feature,
            ServiceLifetime.Scoped,
            true
        );

        builder.OverwriteRepository<InMemoryRepository<TIdentifier, TEntity>>(ServiceLifetime.Singleton);
        builder.OverwriteDeltaEntityUpdater<TrackedEntityDeltaUpdater<TIdentifier, TEntity>, DeltaUpdateEntityUseCase<TIdentifier, TEntity>>();
        LocalProxyHelper.RegisterTrackedReaders(builder);

        builder.OverwriteEntityRemover<HardTrackedRemover<TIdentifier, TEntity>, RemoveEntityUseCase<TIdentifier, TEntity>>();

        dddConfigurator?.Invoke(builder);
        definition.Features.Add(builder.Feature);

        return definition;
    }
}

public static class InMemoryEntityDefinitionExtensions
{
    extension<TTag, TIdentifier, TEntity>(InMemoryEntityDefinition<TTag, TIdentifier, TEntity> definition)
    where TIdentifier : struct, IEquatable<TIdentifier>
    where TEntity : class, IEntity<TIdentifier>
    {
        public InMemoryDddBuilderProxy<TTag, TIdentifier, TEntity> Ddd => new InMemoryDddBuilderProxy<TTag, TIdentifier, TEntity>(definition);

        public InMemoryEntityDefinition<TTag, TIdentifier, TEntity> WithServices(Action<IServiceCollection> action)
        {
            definition.Services.Add(action);

            return definition;
        }
    }
}
