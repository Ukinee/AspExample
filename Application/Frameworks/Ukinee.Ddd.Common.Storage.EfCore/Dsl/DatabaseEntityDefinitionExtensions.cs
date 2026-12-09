using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.Common.Storage.Dsl;
using Ukinee.Ddd.Common.Storage.Dsl.Helpers;
using Ukinee.Ddd.Common.Storage.EfCore.Contracts;
using Ukinee.Ddd.Common.Storage.EfCore.Features;
using Ukinee.Ddd.Common.Storage.EfCore.Repositories;
using Ukinee.Ddd.Common.Storage.UseCases;
using Ukinee.Ddd.Common.Storage.UseCaseServices;
using Ukinee.Dsl.Core.Core;
using Ukinee.Dsl.Core.Extensions;

namespace Ukinee.Ddd.Common.Storage.EfCore.Dsl;

public class HardDeletionDddBuilderProxy<TTag, TIdentifier, TEntity>(HardDeletionDatabaseStorageEntityModule<TTag, TIdentifier, TEntity> module)
where TIdentifier : struct, IEquatable<TIdentifier>
where TEntity : class, IEntity<TIdentifier>
{
    public HardDeletionDatabaseStorageEntityModule<TTag, TIdentifier, TEntity> Module { get; } = module;

    public HardDeletionDatabaseStorageEntityModule<TTag, TIdentifier, TEntity> Register(
        Action<ILocalDddIdentifierAccessValidatorBuilder<TTag, TIdentifier, TEntity, HardDeletionDatabaseStorageEntityModule<TTag, TIdentifier, TEntity>>>
            dddConfigurator,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    {
        methodName ??= nameof(Register);
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);

        return LocalCleanRegisterHelper.RegisterClean<HardDeletionDatabaseStorageEntityModule<TTag, TIdentifier, TEntity>, TTag, TIdentifier, TEntity>(
            Module,
            ServiceLifetime.Scoped,
            Configure,
            methodName,
            filePath,
            lineNumber
        );

        void Configure(LocalStorageDddBuilder<TTag, TIdentifier, TEntity, HardDeletionDatabaseStorageEntityModule<TTag, TIdentifier, TEntity>> builder)
        {
            builder.SetRepository<DbService<TTag, TIdentifier, TEntity>>(
                null,
                extensions =>
                {
                    extensions.AddService<EntityDatabaseFeature<TTag, TIdentifier, TEntity>, IDatabaseFeature<TTag>>(declarationPlace, ServiceLifetime.Singleton);
                },
                methodName,
                filePath,
                lineNumber
            );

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

public static class DatabaseEntityDefinitionExtensions
{
    extension<TTag, TIdentifier, TEntity>(HardDeletionDatabaseStorageEntityModule<TTag, TIdentifier, TEntity> module)
    where TIdentifier : struct, IEquatable<TIdentifier>
    where TEntity : class, IEntity<TIdentifier>
    {
        public HardDeletionDddBuilderProxy<TTag, TIdentifier, TEntity> Ddd => new HardDeletionDddBuilderProxy<TTag, TIdentifier, TEntity>(module);

        public HardDeletionDatabaseStorageEntityModule<TTag, TIdentifier, TEntity> WithServices(
            Action<IServiceCollection> action,
            string? methodName = null,
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0
        )
        {
            methodName ??= nameof(WithServices);
            var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);

            var node = new ActionRegistererNode(declarationPlace, action);

            module.Extensions.Add(node);

            return module;
        }
    }
}
