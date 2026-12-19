using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Dsl;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.Common.Storage.Dsl;
using Ukinee.Ddd.Common.Storage.Dsl.Helpers;
using Ukinee.Ddd.Common.Storage.InMemory.Repositories;
using Ukinee.Ddd.Common.Storage.UseCases;
using Ukinee.Ddd.Common.Storage.UseCaseServices;
using Ukinee.Dsl.Core;
using Ukinee.Dsl.Core.Declarations;

namespace Ukinee.Ddd.Common.Storage.InMemory.Dsl;

public class InMemoryDddBuilderProxy<TTag, TIdentifier, TEntity>(InMemoryEntityModule<TTag, TIdentifier, TEntity> module)
where TIdentifier : struct, IEquatable<TIdentifier>
where TEntity : class, IEntity<TIdentifier>
{
    public InMemoryEntityModule<TTag, TIdentifier, TEntity> Module => module;

    public InMemoryEntityModule<TTag, TIdentifier, TEntity> Register(
        Func<ILocalDddIdentifierAccessValidatorBuilder<TTag, TIdentifier, TEntity, InMemoryEntityModule<TTag, TIdentifier, TEntity>>,
            LocalStorageDddBuilder<TTag, TIdentifier, TEntity, InMemoryEntityModule<TTag, TIdentifier, TEntity>>> dddConfigurator,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    {
        methodName ??= nameof(Register);
        return LocalCleanRegisterHelper.RegisterClean<InMemoryEntityModule<TTag, TIdentifier, TEntity>, TTag, TIdentifier, TEntity>(
            module,
            true,
            ServiceLifetime.Scoped,
            Configure,
            methodName,
            filePath,
            lineNumber,
            DslConstants.Core.Storage.InMemory.Feature
        );

        void Configure(LocalStorageDddBuilder<TTag, TIdentifier, TEntity, InMemoryEntityModule<TTag, TIdentifier, TEntity>> builder)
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
}

public static class InMemoryEntityDefinitionExtensions
{
    extension<TTag, TIdentifier, TEntity>(InMemoryEntityModule<TTag, TIdentifier, TEntity> module)
    where TIdentifier : struct, IEquatable<TIdentifier>
    where TEntity : class, IEntity<TIdentifier>
    {
        public InMemoryDddBuilderProxy<TTag, TIdentifier, TEntity> Ddd => new InMemoryDddBuilderProxy<TTag, TIdentifier, TEntity>(module);

        public InMemoryEntityModule<TTag, TIdentifier, TEntity> WithServices(
            Action<IServiceCollection> action,
            string? methodName = null,
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0
        )
        {
            methodName ??= nameof(WithServices);
            var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
            var featureInformation = new FeatureInformation(DslConstants.Core.Storage.InMemory.Feature);
            var declarationContext = new DeclarationContext(declarationPlace, featureInformation);

            var node = new ActionRegistererNode(declarationContext, action);

            module.Extensions.Add(node);

            return module;
        }
    }
}
