using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Storage.Dsl;
using Ukinee.Ddd.Common.Storage.EfCore.Contracts;
using Ukinee.Ddd.Common.Storage.EfCore.Dsl;
using Ukinee.Ddd.Common.Versioning.Contracts;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.Server.Synchronization.Storage.EfCore.Contracts;
using Ukinee.Ddd.Server.Synchronization.Storage.EfCore.Dsl.Diagnostics;
using Ukinee.Ddd.Server.Synchronization.Storage.EfCore.Features;
using Ukinee.Dsl.Core.Core;
using Ukinee.Dsl.Core.Extensions;

namespace Ukinee.Ddd.Server.Synchronization.Storage.EfCore.Dsl;

public static class DatabaseDddBuilderExtensions
{
    extension<TTag, TIdentifier, TEntity, TModule>(LocalStorageDddBuilder<TTag, TIdentifier, TEntity, TModule> builder)
    where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
    where TIdentifier : struct, IEquatable<TIdentifier>
    where TModule : LocalEntityModule<TTag, TIdentifier, TEntity>, IDatabaseStorageModuleNode
    {
        public LocalStorageDddBuilder<TTag, TIdentifier, TEntity, TModule> WithVersioningFeature(
            string? methodName = null,
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0
        )
        {
            methodName ??= nameof(WithVersioningFeature);
            var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
            var declarationContext = new DeclarationContext(declarationPlace, null);
            var serviceLifetime = ServiceLifetime.Singleton;

            var root = builder.FeatureAggregate.Parent.Parent.Parent;
            RequireDatabaseVersioningSourceOfTruthValidatorHelper.TryAdd<TTag>(root, declarationContext);

            var feature = builder.FeatureAggregate.GetOrCreate(LocalDatabaseDddConstants.Versions, declarationContext);

            feature.AddService<EntityVersionDatabaseFeature<TTag, TIdentifier, TEntity>, IDatabaseFeature<TTag>, IEntityVersionSaveChangesInterceptor<TTag>>(
                declarationContext,
                serviceLifetime
            );

            feature.AddService<EntityTombstoneDatabaseFeature<TTag, TIdentifier, TEntity>, IDatabaseFeature<TTag>, IEntityVersionSaveChangesInterceptor<TTag>>(
                declarationContext,
                serviceLifetime
            );

            feature.AddService<AccessRevocationEntityTombstoneDatabaseFeature<TTag, TIdentifier, TEntity>, IEntityVersionSaveChangesInterceptor<TTag>>(
                declarationContext,
                serviceLifetime
            );

            return builder;
        }
    }
}
