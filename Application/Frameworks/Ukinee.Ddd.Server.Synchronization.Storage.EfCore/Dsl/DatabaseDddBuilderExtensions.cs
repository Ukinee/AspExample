using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.EntityFeatures;
using Ukinee.Ddd.Common.Storage.Dsl;
using Ukinee.Ddd.Common.Storage.EfCore.Contracts;
using Ukinee.Ddd.Common.Storage.EfCore.Dsl;
using Ukinee.Ddd.Common.Versioning.Contracts;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.Server.Synchronization.Storage.EfCore.Contracts;
using Ukinee.Ddd.Server.Synchronization.Storage.EfCore.Dsl.Diagnostics;
using Ukinee.Ddd.Server.Synchronization.Storage.EfCore.Features;
using Ukinee.Dsl.Core.Core;
using Ukinee.Dsl.Core.Core.ServiceDefinitions;
using Ukinee.Dsl.Core.Extensions;

namespace Ukinee.Ddd.Server.Synchronization.Storage.EfCore.Dsl;

public static class DatabaseDddBuilderExtensionsHelper
{
    public static void Register<TTag, TIdentifier, TEntity>(
        DddDefinition<TIdentifier, TEntity> dddDefinition,
        Action<ServiceFeatureDefinition> extensions,
        DeclarationContext declarationContext
    )
    where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
    where TIdentifier : struct, IEquatable<TIdentifier>
    {
        var serviceLifetime = ServiceLifetime.Singleton;

        var root = dddDefinition.Parent.Parent.Parent;
        RequireDatabaseVersioningSourceOfTruthValidatorHelper.TryAdd<TTag>(root, declarationContext);

        var feature = dddDefinition.GetOrCreate(LocalDatabaseDddConstants.Versions, declarationContext);

        feature.AddService<EntityVersionDatabaseFeature<TTag, TIdentifier, TEntity>, IDatabaseFeature<TTag>, IEntityVersionSaveChangesInterceptor<TTag>>(
            declarationContext,
            serviceLifetime
        );

        feature.AddService<EntityTombstoneDatabaseFeature<TTag, TIdentifier, TEntity>, IDatabaseFeature<TTag>>(
            declarationContext,
            serviceLifetime
        );

        feature.AddService<AccessRevocationEntityTombstoneDatabaseSaveChangesInterceptor<TTag, TIdentifier, TEntity>, IEntityVersionSaveChangesInterceptor<TTag>>(
            declarationContext,
            serviceLifetime
        );

        extensions?.Invoke(feature);
    }
}

public static class HardDeletionDatabaseDddBuilderExtensions
{
    extension<TTag, TIdentifier, TEntity, TModule>(LocalStorageDddBuilder<TTag, TIdentifier, TEntity, TModule> builder)
    where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
    where TIdentifier : struct, IEquatable<TIdentifier>
    where TModule : HardDeletionDatabaseEntityModule<TTag, TIdentifier, TEntity>, IDatabaseStorageModuleNode
    {
        public LocalStorageDddBuilder<TTag, TIdentifier, TEntity, TModule> WithVersioningFeature(
            string? methodName = null,
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0,
            string featureKey = "RawVersioning"
        )
        {
            methodName ??= nameof(WithVersioningFeature);

            var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
            var declarationContext = new DeclarationContext(declarationPlace, new FeatureInformation(featureKey));

            DatabaseDddBuilderExtensionsHelper.Register<TTag, TIdentifier, TEntity>(
                builder.FeatureAggregate,
                (feature) =>
                {
                    feature.AddService<HardDeletionEntityTombstoneDatabaseSaveChangesInterceptor<TTag, TIdentifier, TEntity>, IEntityVersionSaveChangesInterceptor<TTag>>(
                        declarationContext,
                        ServiceLifetime.Singleton
                    );
                },
                declarationContext
            );

            return builder;
        }
    }
}

public static class SoftDeletionDatabaseDddBuilderExtensions
{
    extension<TTag, TIdentifier, TEntity, TModule>(LocalStorageDddBuilder<TTag, TIdentifier, TEntity, TModule> builder)
    where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>, IEntityWithSoftDelete<TEntity>
    where TIdentifier : struct, IEquatable<TIdentifier>
    where TModule : SoftDeletionDatabaseEntityModule<TTag, TIdentifier, TEntity>, IDatabaseStorageModuleNode
    {
        public LocalStorageDddBuilder<TTag, TIdentifier, TEntity, TModule> WithVersioningFeature(
            string? methodName = null,
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0,
            string featureKey = "RawVersioning"
        )
        {
            methodName ??= nameof(WithVersioningFeature);

            var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
            var declarationContext = new DeclarationContext(declarationPlace, new FeatureInformation(featureKey));

            DatabaseDddBuilderExtensionsHelper.Register<TTag, TIdentifier, TEntity>(
                builder.FeatureAggregate,
                (feature) =>
                {
                    feature.AddService<SoftDeletionEntityTombstoneDatabaseSaveChangesInterceptor<TTag, TIdentifier, TEntity>, IEntityVersionSaveChangesInterceptor<TTag>>(
                        declarationContext,
                        ServiceLifetime.Singleton
                    );
                },
                declarationContext
            );

            return builder;
        }
    }
}
