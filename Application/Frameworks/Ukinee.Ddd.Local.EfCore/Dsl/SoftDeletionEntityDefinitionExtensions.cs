using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.EntityFeatures.Contracts;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.DependencyInjection.Extensions;
using Ukinee.Ddd.Local.Dsl;
using Ukinee.Ddd.Local.Dsl.Helpers;
using Ukinee.Ddd.Local.EfCore.Contracts;
using Ukinee.Ddd.Local.EfCore.Features;
using Ukinee.Ddd.Local.EfCore.Repositories;
using Ukinee.Ddd.Local.EfCore.SoftDeletion.UseCaseServices;
using Ukinee.Ddd.Local.UseCases;
using Ukinee.Ddd.Local.UseCaseServices;

namespace Ukinee.Ddd.Local.EfCore.Dsl;

public class SoftDeletionDddBuilderProxy<TTag, TIdentifier, TEntity>(SoftDeletionDatabaseStorageEntityModule<TTag, TIdentifier, TEntity> module)
where TIdentifier : struct, IEquatable<TIdentifier>
where TEntity : class, IEntity<TIdentifier>, IEntityWithSoftDelete<TEntity>
{
    public SoftDeletionDatabaseStorageEntityModule<TTag, TIdentifier, TEntity> Module { get; } = module;

    public SoftDeletionDatabaseStorageEntityModule<TTag, TIdentifier, TEntity> Register(
        Func<ILocalDddIdentifierAccessValidatorBuilder<TTag, TIdentifier, TEntity, SoftDeletionDatabaseStorageEntityModule<TTag, TIdentifier, TEntity>>,
            LocalStorageDddBuilder<TTag, TIdentifier, TEntity, SoftDeletionDatabaseStorageEntityModule<TTag, TIdentifier, TEntity>>> dddConfigurator,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    {
        methodName ??= nameof(Register);
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);

        return LocalCleanRegisterHelper.RegisterClean<SoftDeletionDatabaseStorageEntityModule<TTag, TIdentifier, TEntity>, TTag, TIdentifier, TEntity>(
            module,
            ServiceLifetime.Scoped,
            Configure,
            methodName,
            filePath,
            lineNumber
        );

        void Configure(LocalStorageDddBuilder<TTag, TIdentifier, TEntity, SoftDeletionDatabaseStorageEntityModule<TTag, TIdentifier, TEntity>> builder)
        {
            builder.SetRepository<DbService<TTag, TIdentifier, TEntity>>(
                null,
                extensions =>
                {
                    extensions.AddService<EntityDatabaseFeature<TTag, TIdentifier, TEntity>, IDatabaseFeature<TTag>>(declarationPlace, ServiceLifetime.Singleton);
                    extensions.AddService<SoftDeleteDatabaseFeature<TTag, TIdentifier, TEntity>, IDatabaseFeature<TTag>>(declarationPlace, ServiceLifetime.Singleton);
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
            builder.SetRemover<SoftTrackedRemover<TIdentifier, TEntity>>(methodName, filePath, lineNumber);

            dddConfigurator.Invoke(builder);
        }
    }
}

public static class SoftDeletionEntityDefinitionExtensions
{
    extension<TTag, TIdentifier, TEntity>(SoftDeletionDatabaseStorageEntityModule<TTag, TIdentifier, TEntity> module)
    where TIdentifier : struct, IEquatable<TIdentifier>
    where TEntity : class, IEntity<TIdentifier>, IEntityWithSoftDelete<TEntity>
    {
        public SoftDeletionDddBuilderProxy<TTag, TIdentifier, TEntity> Ddd => new SoftDeletionDddBuilderProxy<TTag, TIdentifier, TEntity>(module);

        public SoftDeletionDatabaseStorageEntityModule<TTag, TIdentifier, TEntity> WithServices(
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
