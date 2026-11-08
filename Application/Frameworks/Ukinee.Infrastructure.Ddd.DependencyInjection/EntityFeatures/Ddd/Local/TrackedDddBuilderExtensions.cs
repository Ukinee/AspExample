using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Ukinee.Infrastructure.Ddd.Common.Entities;
using Ukinee.Infrastructure.Ddd.Common.EntityFeatures.Contracts;
using Ukinee.Infrastructure.Ddd.DependencyInjection.Core;
using Ukinee.Infrastructure.Ddd.DependencyInjection.Utils;
using Ukinee.Infrastructure.Ddd.Local.EfCore.Core;
using Ukinee.Infrastructure.Ddd.Local.EfCore.Versioning.Contracts;
using Ukinee.Infrastructure.Ddd.Local.EfCore.Versioning.Features;
using Ukinee.Infrastructure.Ddd.Local.EfCore.Versioning.Services;

namespace Ukinee.Infrastructure.Ddd.DependencyInjection.EntityFeatures.Ddd.Local;

file static class Helper
{
    public static void VersionFeature<TTag, TIdentifier, TEntity>(IServiceCollection sc)
    where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
    where TIdentifier : struct
    {
        sc.Add([..PayloadHelper.Singleton<IVersionReader<TEntity>, VersionReader<TTag, TIdentifier, TEntity>>()]);

        sc.AddSingleton<EntityVersionDatabaseFeature<TTag, TIdentifier, TEntity>>();

        sc.AddSingleton<IEntityDatabaseFeature<TTag>, EntityVersionDatabaseFeature<TTag, TIdentifier, TEntity>>(sp =>
            sp.GetRequiredService<EntityVersionDatabaseFeature<TTag, TIdentifier, TEntity>>()
        );

        sc.AddSingleton<IEntityVersionSaveChangesInterceptor<TTag>, EntityVersionDatabaseFeature<TTag, TIdentifier, TEntity>>(sp =>
            sp.GetRequiredService<EntityVersionDatabaseFeature<TTag, TIdentifier, TEntity>>()
        );
    }

    public static void VersionedTombstoneFeature<TTag, TIdentifier, TEntity>(IServiceCollection sc)
    where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
    where TIdentifier : struct
    {
        sc.AddSingleton<EntityTombstoneDatabaseFeature<TTag, TIdentifier, TEntity>>();

        sc.AddSingleton<IEntityDatabaseFeature<TTag>, EntityTombstoneDatabaseFeature<TTag, TIdentifier, TEntity>>(sp =>
            sp.GetRequiredService<EntityTombstoneDatabaseFeature<TTag, TIdentifier, TEntity>>()
        );

        sc.AddSingleton<IEntityVersionSaveChangesInterceptor<TTag>, EntityTombstoneDatabaseFeature<TTag, TIdentifier, TEntity>>(sp =>
            sp.GetRequiredService<EntityTombstoneDatabaseFeature<TTag, TIdentifier, TEntity>>()
        );
    }
}

public static class TrackedDddBuilderExtensions
{
    extension<TTag, TIdentifier, TEntity>(
        TrackedDddBuilder<TTag, TIdentifier, TEntity, ModuleDefinition<TTag>.HardDeletionDatabaseEntityDefinition<TIdentifier, TEntity>> builder
    )
    where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
    where TIdentifier : struct
    {
        public TrackedDddBuilder<TTag, TIdentifier, TEntity, ModuleDefinition<TTag>.HardDeletionDatabaseEntityDefinition<TIdentifier, TEntity>> WithVersioningFeature()
        {
            builder.Feature.Extensions.Add(Helper.VersionFeature<TTag, TIdentifier, TEntity>);
            builder.Feature.Extensions.Add(Helper.VersionedTombstoneFeature<TTag, TIdentifier, TEntity>);

            return builder;
        }
    }

    extension<TTag, TIdentifier, TEntity>(
        TrackedDddBuilder<TTag, TIdentifier, TEntity, ModuleDefinition<TTag>.SoftDeletionDatabaseEntityDefinition<TIdentifier, TEntity>> builder
    )
    where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>, IEntityWithSoftDelete<TEntity>
    where TIdentifier : struct
    {
        public TrackedDddBuilder<TTag, TIdentifier, TEntity, ModuleDefinition<TTag>.SoftDeletionDatabaseEntityDefinition<TIdentifier, TEntity>> WithVersioningFeature()
        {
            builder.Feature.Extensions.Add(Helper.VersionFeature<TTag, TIdentifier, TEntity>);

            return builder;
        }
    }
}
