using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Dsl;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.EntityFeatures.Contracts;
using Ukinee.Ddd.Common.UseCases;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.Extensions.Versioning.Contracts;
using Ukinee.Ddd.Extensions.Versioning.InMemory.Transacted;
using Ukinee.Ddd.Local.Dsl;
using Ukinee.Ddd.Local.InMemory.Dsl;
using Ukinee.Ddd.Local.UseCases;
using Ukinee.Ddd.Local.UseCaseServices;

namespace Ukinee.Ddd.Extensions.Versioning.InMemory.Dsl;

public static class InMemoryDddBuilderProxyExtensions
{
    extension<TTag, TIdentifier, TEntity>(InMemoryDddBuilderProxy<TTag, TIdentifier, TEntity> proxy)
    where TIdentifier : struct, IEquatable<TIdentifier>
    where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
    {
        public InMemoryEntityDefinition<TTag, TIdentifier, TEntity> RegisterAsTransactedInMemoryState(
            Func<ITrackedDddIdentifierAccessValidatorBuilder<TTag, TIdentifier, TEntity, InMemoryEntityDefinition<TTag, TIdentifier, TEntity>>,
                TrackedDddBuilder<TTag, TIdentifier, TEntity, InMemoryEntityDefinition<TTag, TIdentifier, TEntity>>> dddConfigurator
        )
        {
            var feature = new DddDefinition<TIdentifier, TEntity>();

            var builder = new TrackedDddBuilder<TTag, TIdentifier, TEntity, InMemoryEntityDefinition<TTag, TIdentifier, TEntity>>(
                feature,
                ServiceLifetime.Scoped,
                false
            );

            var store = ServiceDescriptor.Singleton<InMemoryStore<TIdentifier, TEntity>, InMemoryStore<TIdentifier, TEntity>>();

            builder.OverwriteRepository<TransactedInMemoryRepository<TTag, TIdentifier, TEntity>>([store]);
            builder.OverwriteDeltaEntityUpdater<TrackedEntityDeltaUpdater<TIdentifier, TEntity>, DeltaUpdateEntityUseCase<TIdentifier, TEntity>>();
            LocalProxyHelper.RegisterTrackedReaders(builder);

            builder.OverwriteEntityRemover<HardTrackedRemover<TIdentifier, TEntity>, RemoveEntityUseCase<TIdentifier, TEntity>>();

            dddConfigurator?.Invoke(builder);
            proxy.Definition.Features.Add(builder.Feature);

            return proxy.Definition;
        }
    }
}
