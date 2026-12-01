using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.EntityFeatures.Contracts;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.DependencyInjection.Extensions;
using Ukinee.Ddd.Local.Dsl;
using Ukinee.Ddd.Local.EfCore.Contracts;
using Ukinee.Ddd.Local.EfCore.Features;
using Ukinee.Ddd.Local.EfCore.Repositories;
using Ukinee.Ddd.Local.EfCore.SoftDeletion.DatabaseFeatures;
using Ukinee.Ddd.Local.EfCore.SoftDeletion.UseCaseServices;
using Ukinee.Ddd.Local.UseCases;
using Ukinee.Ddd.Local.UseCaseServices;

namespace Ukinee.Ddd.Local.EfCore.SoftDeletion.Dsl;

public class SoftDeletionDddBuilderProxy<TTag, TIdentifier, TEntity>(SoftDeletionDatabaseStorageEntityModule<TTag, TIdentifier, TEntity> module)
where TIdentifier : struct, IEquatable<TIdentifier>
where TEntity : class, IEntity<TIdentifier>, IEntityWithSoftDelete<TEntity>
{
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

        return ConfigureClean(ServiceLifetime.Scoped, Configure, methodName, filePath, lineNumber);

        void Configure(LocalStorageDddBuilder<TTag, TIdentifier, TEntity, SoftDeletionDatabaseStorageEntityModule<TTag, TIdentifier, TEntity>> builder)
        {
            builder.SetRepository<DbService<TIdentifier, TEntity, TTag>>(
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

    public SoftDeletionDatabaseStorageEntityModule<TTag, TIdentifier, TEntity> ConfigureClean(
        ServiceLifetime defaultServiceLifetime,
        Action<LocalStorageDddBuilder<TTag, TIdentifier, TEntity, SoftDeletionDatabaseStorageEntityModule<TTag, TIdentifier, TEntity>>> dddConfigurator,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    {
        methodName ??= nameof(ConfigureClean);
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);

        var feature = new DddDefinition<TIdentifier, TEntity>(declarationPlace);

        var builder = new LocalStorageDddBuilder<TTag, TIdentifier, TEntity, SoftDeletionDatabaseStorageEntityModule<TTag, TIdentifier, TEntity>>(
            module,
            feature,
            defaultServiceLifetime,
            false
        );

        dddConfigurator.Invoke(builder);

        module.Add(feature);

        return module;
    }
}

public static class SoftDeletionEntityDefinitionExtensions
{
    extension<TTag, TIdentifier, TEntity>(SoftDeletionDatabaseStorageEntityModule<TTag, TIdentifier, TEntity> module)
    where TIdentifier : struct, IEquatable<TIdentifier>
    where TEntity : class, IEntity<TIdentifier>, IEntityWithSoftDelete<TEntity>
    {
        public SoftDeletionDddBuilderProxy<TTag, TIdentifier, TEntity> Ddd => new SoftDeletionDddBuilderProxy<TTag, TIdentifier, TEntity>(module);

        public SoftDeletionDatabaseStorageEntityModule<TTag, TIdentifier, TEntity> WithServices(Action<IServiceCollection> action)
        {
            module.UserServices.Add(action);

            return module;
        }
    }
}
