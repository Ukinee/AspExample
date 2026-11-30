using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.EntityFeatures.Contracts;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.DependencyInjection.Extensions;
using Ukinee.Ddd.Extensions.Versioning.Contracts;
using Ukinee.Ddd.Extensions.Versioning.EfCore.Contracts;
using Ukinee.Ddd.Extensions.Versioning.EfCore.Features;
using Ukinee.Ddd.Local.Dsl;
using Ukinee.Ddd.Local.EfCore.Contracts;

namespace Ukinee.Ddd.Extensions.Versioning.EfCore.Dsl;

public static class LocalDatabaseVersioningConstants
{
    public const string VersionFeatures = "Version.Database.VersionFeatures";
}

public static class DatabaseDddBuilderExtensions
{
    extension<TTag, TIdentifier, TEntity>(LocalStorageDddBuilder<TTag, TIdentifier, TEntity, HardDeletionDatabaseStorageEntityModule<TTag, TIdentifier, TEntity>> builder)
    where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
    where TIdentifier : struct, IEquatable<TIdentifier>
    {
        public LocalStorageDddBuilder<TTag, TIdentifier, TEntity, HardDeletionDatabaseStorageEntityModule<TTag, TIdentifier, TEntity>> WithVersioningFeature(
            string? methodName = null,
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0
        )
        {
            methodName ??= nameof(WithVersioningFeature);   
            Register<TTag, TIdentifier, TEntity>(ServiceLifetime.Singleton, builder.FeatureAggregate, methodName, filePath, lineNumber);

            return builder;
        }
    }

    extension<TTag, TIdentifier, TEntity>(LocalStorageDddBuilder<TTag, TIdentifier, TEntity, SoftDeletionDatabaseStorageEntityModule<TTag, TIdentifier, TEntity>> builder)
    where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>, IEntityWithSoftDelete<TEntity>
    where TIdentifier : struct, IEquatable<TIdentifier>
    {
        public LocalStorageDddBuilder<TTag, TIdentifier, TEntity, SoftDeletionDatabaseStorageEntityModule<TTag, TIdentifier, TEntity>> WithVersioningFeature(
            string? methodName = null,
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0
        )
        {
            methodName ??= nameof(WithVersioningFeature);   
            Register<TTag, TIdentifier, TEntity>(ServiceLifetime.Singleton, builder.FeatureAggregate, methodName, filePath, lineNumber);

            return builder;
        }
    }

    private static void Register<TTag, TIdentifier, TEntity>(
        ServiceLifetime serviceLifetime,
        DddDefinition<TIdentifier, TEntity> definition,
        string methodName,
        string filePath,
        int lineNumber
    )
    where TIdentifier : struct, IEquatable<TIdentifier>
    where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
    {
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);

        var feature = definition.GetOrCreate(LocalDatabaseVersioningConstants.VersionFeatures, declarationPlace);

        feature.AddService<EntityVersionDatabaseFeature<TTag, TIdentifier, TEntity>, IDatabaseFeature<TTag>, IEntityVersionSaveChangesInterceptor<TTag>>(
            declarationPlace,
            serviceLifetime
        );

        feature.AddService<EntityTombstoneDatabaseFeature<TTag, TIdentifier, TEntity>, IDatabaseFeature<TTag>, IEntityVersionSaveChangesInterceptor<TTag>>(
            declarationPlace,
            serviceLifetime
        );

        feature.AddService<AccessRevocationEntityTombstoneDatabaseFeature<TTag, TIdentifier, TEntity>, IEntityVersionSaveChangesInterceptor<TTag>>(
            declarationPlace,
            serviceLifetime
        );
    }
}
