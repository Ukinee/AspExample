using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Dsl;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.EntityFeatures;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.Common.Storage.Dsl;
using Ukinee.Ddd.Common.Storage.Dsl.Helpers;
using Ukinee.Ddd.Common.Storage.EfCore.Contracts;
using Ukinee.Ddd.Common.Storage.EfCore.Features;
using Ukinee.Ddd.Common.Storage.EfCore.Repositories;
using Ukinee.Ddd.Common.Storage.UseCases;
using Ukinee.Ddd.Common.Storage.UseCaseServices;
using Ukinee.Dsl.Core;
using Ukinee.Dsl.Core.Declarations;
using Ukinee.Dsl.Core.Extensions;

namespace Ukinee.Ddd.Common.Storage.EfCore.Dsl;

public class SoftDeletionDddBuilderProxy<TTag, TIdentifier, TEntity>(SoftDeletionDatabaseEntityModule<TTag, TIdentifier, TEntity> module)
where TIdentifier : struct, IEquatable<TIdentifier>
where TEntity : class, IEntity<TIdentifier>, IEntityWithSoftDelete<TEntity>
{
    public SoftDeletionDatabaseEntityModule<TTag, TIdentifier, TEntity> Module { get; } = module;

    public SoftDeletionDatabaseEntityModule<TTag, TIdentifier, TEntity> Register(
        Func<ILocalDddIdentifierAccessValidatorBuilder<TTag, TIdentifier, TEntity, SoftDeletionDatabaseEntityModule<TTag, TIdentifier, TEntity>>,
            LocalStorageDddBuilder<TTag, TIdentifier, TEntity, SoftDeletionDatabaseEntityModule<TTag, TIdentifier, TEntity>>> dddConfigurator,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    {
        methodName ??= nameof(Register);
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        var featureInformation = new FeatureInformation(DslConstants.Core.Storage.Database.Feature);
        var declarationContext = new DeclarationContext(declarationPlace, featureInformation);

        return LocalCleanRegisterHelper.RegisterClean<SoftDeletionDatabaseEntityModule<TTag, TIdentifier, TEntity>, TTag, TIdentifier, TEntity>(
            module,
            false,
            ServiceLifetime.Scoped,
            Configure,
            methodName,
            filePath,
            lineNumber,
            featureInformation.Key
        );

        void Configure(LocalStorageDddBuilder<TTag, TIdentifier, TEntity, SoftDeletionDatabaseEntityModule<TTag, TIdentifier, TEntity>> builder)
        {
            builder.SetRepository<DbService<TTag, TIdentifier, TEntity>>(
                null,
                extensions =>
                {
                    extensions.AddService<EntityDatabaseFeature<TTag, TIdentifier, TEntity>, IDatabaseFeature<TTag>>(declarationContext, ServiceLifetime.Singleton);
                    extensions.AddService<SoftDeleteDatabaseFeature<TTag, TIdentifier, TEntity>, IDatabaseFeature<TTag>>(declarationContext, ServiceLifetime.Singleton);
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
            builder.SetRemover<SoftLocalRemover<TIdentifier, TEntity>>(methodName, filePath, lineNumber);

            dddConfigurator.Invoke(builder);
        }
    }
}

public static class SoftDeletionEntityDefinitionExtensions
{
    extension<TTag, TIdentifier, TEntity>(SoftDeletionDatabaseEntityModule<TTag, TIdentifier, TEntity> module)
    where TIdentifier : struct, IEquatable<TIdentifier>
    where TEntity : class, IEntity<TIdentifier>, IEntityWithSoftDelete<TEntity>
    {
        public SoftDeletionDddBuilderProxy<TTag, TIdentifier, TEntity> Ddd => new SoftDeletionDddBuilderProxy<TTag, TIdentifier, TEntity>(module);

        public SoftDeletionDatabaseEntityModule<TTag, TIdentifier, TEntity> WithServices(
            Action<IServiceCollection> action,
            string? methodName = null,
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0
        )
        {
            methodName ??= nameof(WithServices);
            var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
            var featureInformation = new FeatureInformation(DslConstants.Core.Storage.Database.Feature);
            var declarationContext = new DeclarationContext(declarationPlace, featureInformation);

            var node = new ActionRegistererNode(declarationContext, action);

            module.Extensions.Add(node);

            return module;
        }
    }
}
