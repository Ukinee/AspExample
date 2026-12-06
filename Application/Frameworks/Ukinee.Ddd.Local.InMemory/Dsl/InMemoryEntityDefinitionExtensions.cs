using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.Local.Dsl;
using Ukinee.Ddd.Local.InMemory.Repositories;
using Ukinee.Ddd.Local.UseCases;
using Ukinee.Ddd.Local.UseCaseServices;

namespace Ukinee.Ddd.Local.InMemory.Dsl;

public class InMemoryDddBuilderProxy<TTag, TIdentifier, TEntity>(InMemoryStorageEntityModule<TTag, TIdentifier, TEntity> module)
where TIdentifier : struct, IEquatable<TIdentifier>
where TEntity : class, IEntity<TIdentifier>
{
    public InMemoryStorageEntityModule<TTag, TIdentifier, TEntity> Module => module;

    public InMemoryStorageEntityModule<TTag, TIdentifier, TEntity> Register(
        Func<ILocalDddIdentifierAccessValidatorBuilder<TTag, TIdentifier, TEntity, InMemoryStorageEntityModule<TTag, TIdentifier, TEntity>>,
            LocalStorageDddBuilder<TTag, TIdentifier, TEntity, InMemoryStorageEntityModule<TTag, TIdentifier, TEntity>>> dddConfigurator,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    {
        methodName ??= nameof(Register);

        return ConfigureClean(ServiceLifetime.Scoped, Configure, methodName, filePath, lineNumber);

        void Configure(LocalStorageDddBuilder<TTag, TIdentifier, TEntity, InMemoryStorageEntityModule<TTag, TIdentifier, TEntity>> builder)
        {
            builder.SetRepository<InMemoryRepository<TIdentifier, TEntity>>(ServiceLifetime.Singleton, null, methodName, filePath, lineNumber);

            builder.SetDeltaUpdater<LocalEntityDeltaUpdater<TIdentifier, TEntity>, LocalDeltaUpdateEntityUseCase<TIdentifier, TEntity>>(
                null,
                methodName,
                filePath,
                lineNumber
            );

            builder.SetLocalReader<LocalReader<TIdentifier, TEntity>>(null, methodName, filePath, lineNumber);
            builder.SetRemover<HardLocalRemover<TIdentifier, TEntity>>(methodName, filePath, lineNumber);

            dddConfigurator.Invoke(builder);
        }
    }

    public InMemoryStorageEntityModule<TTag, TIdentifier, TEntity> ConfigureClean(
        ServiceLifetime defaultServiceLifetime,
        Action<LocalStorageDddBuilder<TTag, TIdentifier, TEntity, InMemoryStorageEntityModule<TTag, TIdentifier, TEntity>>> dddConfigurator,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    {
        methodName ??= nameof(ConfigureClean);
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);

        var feature = new DddDefinition<TIdentifier, TEntity>(declarationPlace, module);
        module.Features.Add(feature);

        var builder = new LocalStorageDddBuilder<TTag, TIdentifier, TEntity, InMemoryStorageEntityModule<TTag, TIdentifier, TEntity>>(
            module,
            feature,
            defaultServiceLifetime,
            true
        );

        dddConfigurator.Invoke(builder);

        return module;
    }
}

public static class InMemoryEntityDefinitionExtensions
{
    extension<TTag, TIdentifier, TEntity>(InMemoryStorageEntityModule<TTag, TIdentifier, TEntity> module)
    where TIdentifier : struct, IEquatable<TIdentifier>
    where TEntity : class, IEntity<TIdentifier>
    {
        public InMemoryDddBuilderProxy<TTag, TIdentifier, TEntity> Ddd => new InMemoryDddBuilderProxy<TTag, TIdentifier, TEntity>(module);

        public InMemoryStorageEntityModule<TTag, TIdentifier, TEntity> WithServices(Action<IServiceCollection> action,
            string? methodName = null,
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0)
        {
            methodName ??= nameof(WithServices);
            var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);

            var node = new ActionRegistererNode(declarationPlace, action);

            module.Extensions.Add(node);

            return module;
        }
    }
}
