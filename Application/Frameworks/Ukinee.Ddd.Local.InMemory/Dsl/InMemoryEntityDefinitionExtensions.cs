using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Dsl;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.UseCases;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.Local.Dsl;
using Ukinee.Ddd.Local.InMemory.Repositories;
using Ukinee.Ddd.Local.UseCases;
using Ukinee.Ddd.Local.UseCaseServices;

namespace Ukinee.Ddd.Local.InMemory.Dsl;

public class InMemoryDddBuilderProxy<TTag, TIdentifier, TEntity>(InMemoryEntityModule<TTag, TIdentifier, TEntity> module)
where TIdentifier : struct, IEquatable<TIdentifier>
where TEntity : class, IEntity<TIdentifier>
{
    public InMemoryEntityModule<TTag, TIdentifier, TEntity> Module => module;

    public InMemoryEntityModule<TTag, TIdentifier, TEntity> Register(
        Func<ITrackedDddIdentifierAccessValidatorBuilder<TTag, TIdentifier, TEntity, InMemoryEntityModule<TTag, TIdentifier, TEntity>>,
            TrackedDddBuilder<TTag, TIdentifier, TEntity, InMemoryEntityModule<TTag, TIdentifier, TEntity>>> dddConfigurator,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    {
        var declarationPlace = new DeclarationPlace(filePath, lineNumber);
        
        var feature = new DddDefinition<TIdentifier, TEntity>(declarationPlace);

        var builder = new TrackedDddBuilder<TTag, TIdentifier, TEntity, InMemoryEntityModule<TTag, TIdentifier, TEntity>>(
            feature,
            ServiceLifetime.Scoped,
            true
        );

        builder.OverwriteRepository<InMemoryRepository<TIdentifier, TEntity>>(ServiceLifetime.Singleton);
        builder.OverwriteDeltaEntityUpdater<TrackedEntityDeltaUpdater<TIdentifier, TEntity>, DeltaUpdateEntityUseCase<TIdentifier, TEntity>>();
        LocalProxyHelper.RegisterTrackedReaders(builder);

        builder.OverwriteEntityRemover<HardTrackedRemover<TIdentifier, TEntity>, RemoveEntityUseCase<TIdentifier, TEntity>>();

        dddConfigurator?.Invoke(builder);
        module.Features.Add(builder.FeatureAggregate);

        return module;
    }
}

public static class InMemoryEntityDefinitionExtensions
{
    extension<TTag, TIdentifier, TEntity>(InMemoryEntityModule<TTag, TIdentifier, TEntity> module)
    where TIdentifier : struct, IEquatable<TIdentifier>
    where TEntity : class, IEntity<TIdentifier>
    {
        public InMemoryDddBuilderProxy<TTag, TIdentifier, TEntity> Ddd => new InMemoryDddBuilderProxy<TTag, TIdentifier, TEntity>(module);

        public InMemoryEntityModule<TTag, TIdentifier, TEntity> WithServices(Action<IServiceCollection> action)
        {
            module.Services.Add(action);

            return module;
        }
    }
}
