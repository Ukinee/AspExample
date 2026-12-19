using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Dsl;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.EntityFeatures;
using Ukinee.Ddd.Common.Storage.Dsl;
using Ukinee.Ddd.Common.Synchronization.Domain;
using Ukinee.Ddd.Common.Synchronization.Dsl;
using Ukinee.Ddd.Common.Versioning.Contracts;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.Server.Synchronization.Contracts;
using Ukinee.Ddd.Server.Synchronization.Dsl;
using Ukinee.Ddd.Server.Synchronization.Implementations;
using Ukinee.Ddd.Server.Synchronization.Storage.EfCore.Services;
using Ukinee.Dsl.Core.Declarations;
using Ukinee.Dsl.Core.Extensions;

namespace Ukinee.Ddd.Server.Synchronization.Storage.EfCore.Dsl;

public static class SynchronizationSourceOfTruthHelper
{
    public static void Register<TTag, TIdentifier, TEntity, TModule>(
        DddDefinition<TIdentifier, TEntity> feature,
        DeclarationContext declarationContext
    )
    where TIdentifier : struct, IEquatable<TIdentifier>
    where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
    where TModule : LocalEntityModule<TTag, TIdentifier, TEntity>, IDatabaseStorageModuleNode
    {
        SyncServerConsistencyValidator<TTag, TIdentifier, TEntity>.TryAdd(feature.Parent, declarationContext);

        var tombstoneKey = DslConstants.Extensions.Versioning.VersioningFeature<TEntity, Tombstone<TIdentifier, TEntity>>();
        var tombstoneDef = feature.GetOrCreate(tombstoneKey, declarationContext);

        var simpleTombstoneKey = DslConstants.Extensions.Versioning.VersioningFeature<TEntity, SimpleTombstone<TIdentifier, TEntity>>();
        var simpleDef = feature.GetOrCreate(simpleTombstoneKey, declarationContext);

        var repositoryKey = DslConstants.Core.Storage.Ddd.Repository;
        var repositoryDef = feature.GetOrCreate(repositoryKey, declarationContext);

        tombstoneDef.AddService<TombstoneSyncDataReader<TIdentifier, TEntity>, ISyncDataReader<TIdentifier, TEntity, Tombstone<TIdentifier, TEntity>>>(
            declarationContext,
            ServiceLifetime.Scoped
        );

        simpleDef.AddService<SimpleTombstoneSyncDataReader<TIdentifier, TEntity>, ISyncDataReader<TIdentifier, TEntity, SimpleTombstone<TIdentifier, TEntity>>>(
            declarationContext,
            ServiceLifetime.Scoped
        );

        repositoryDef.AddService<TombstoneReader<TTag, TIdentifier, TEntity>, ITombstoneReader<TIdentifier, TEntity>>(
            declarationContext,
            ServiceLifetime.Scoped
        );

        repositoryDef.AddService<DatabaseTombstoneRepository<TTag, TIdentifier, TEntity>, ITombstoneRepository<TIdentifier, TEntity>>(
            declarationContext,
            ServiceLifetime.Scoped
        );
    }
}

public static class AsHardDeletionSynchronizationSourceOfTruthExtension
{
    extension<TTag, TIdentifier, TEntity, TModule>(LocalStorageDddBuilder<TTag, TIdentifier, TEntity, TModule> builder)
    where TIdentifier : struct, IEquatable<TIdentifier>
    where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
    where TModule : HardDeletionDatabaseEntityModule<TTag, TIdentifier, TEntity>, IDatabaseStorageModuleNode
    {
        public LocalStorageDddBuilder<TTag, TIdentifier, TEntity, TModule> AsSynchronizationSourceOfTruth(
            string? methodName = null,
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0
        )
        {
            Debug.Assert(DslConstants.Extensions.Synchronization.Server.AsSynchronizationSourceOfTruth == nameof(AsSynchronizationSourceOfTruth));
            methodName ??= nameof(AsSynchronizationSourceOfTruth);
            var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
            var featureInformation = new FeatureInformation(DslConstants.Extensions.Synchronization.Server.Feature);
            var declarationContext = new DeclarationContext(declarationPlace, featureInformation);

            SynchronizationSourceOfTruthHelper.Register<TTag, TIdentifier, TEntity, TModule>(builder.FeatureAggregate, declarationContext);

            builder.WithVersioningFeature();

            return builder;
        }
    }
}

public static class AsSoftDeletionSynchronizationSourceOfTruthExtension
{
    extension<TTag, TIdentifier, TEntity, TModule>(LocalStorageDddBuilder<TTag, TIdentifier, TEntity, TModule> builder)
    where TIdentifier : struct, IEquatable<TIdentifier>
    where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>, IEntityWithSoftDelete<TEntity>
    where TModule : SoftDeletionDatabaseEntityModule<TTag, TIdentifier, TEntity>, IDatabaseStorageModuleNode
    {
        public LocalStorageDddBuilder<TTag, TIdentifier, TEntity, TModule> AsSynchronizationSourceOfTruth(
            string? methodName = null,
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0
        )
        {
            Debug.Assert(DslConstants.Extensions.Synchronization.Server.AsSynchronizationSourceOfTruth == nameof(AsSynchronizationSourceOfTruth));

            methodName ??= nameof(AsSynchronizationSourceOfTruth);
            var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
            var featureInformation = new FeatureInformation(DslConstants.Extensions.Synchronization.Server.Feature);
            var declarationContext = new DeclarationContext(declarationPlace, featureInformation);

            SynchronizationSourceOfTruthHelper.Register<TTag, TIdentifier, TEntity, TModule>(builder.FeatureAggregate, declarationContext);

            builder.WithVersioningFeature();

            return builder;
        }
    }
}
