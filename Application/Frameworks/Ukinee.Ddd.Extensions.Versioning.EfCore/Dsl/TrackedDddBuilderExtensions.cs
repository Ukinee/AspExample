using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.EntityFeatures.Contracts;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.Extensions.Versioning.Contracts;
using Ukinee.Ddd.Extensions.Versioning.EfCore.Contracts;
using Ukinee.Ddd.Extensions.Versioning.EfCore.Features;
using Ukinee.Ddd.Local.Dsl;
using Ukinee.Ddd.Local.EfCore.Contracts;

namespace Ukinee.Ddd.Extensions.Versioning.EfCore.Dsl;

file static class Helper
{
    public static void VersionFeature<TTag, TIdentifier, TEntity>(IServiceCollection sc)
    where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
    where TIdentifier : struct
    {
        sc.AddSingleton<EntityVersionDatabaseFeature<TTag, TIdentifier, TEntity>>();

        sc.AddSingleton<IDatabaseFeature<TTag>, EntityVersionDatabaseFeature<TTag, TIdentifier, TEntity>>(sp =>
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
        sc.AddSingleton<AccessRevocationEntityTombstoneDatabaseFeature<TTag, TIdentifier, TEntity>>();

        sc.AddSingleton<IDatabaseFeature<TTag>, EntityTombstoneDatabaseFeature<TTag, TIdentifier, TEntity>>(sp =>
            sp.GetRequiredService<EntityTombstoneDatabaseFeature<TTag, TIdentifier, TEntity>>()
        );

        sc.AddSingleton<IEntityVersionSaveChangesInterceptor<TTag>, EntityTombstoneDatabaseFeature<TTag, TIdentifier, TEntity>>(sp =>
            sp.GetRequiredService<EntityTombstoneDatabaseFeature<TTag, TIdentifier, TEntity>>()
        );

        sc.AddSingleton<IEntityVersionSaveChangesInterceptor<TTag>, AccessRevocationEntityTombstoneDatabaseFeature<TTag, TIdentifier, TEntity>>(sp =>
            sp.GetRequiredService<AccessRevocationEntityTombstoneDatabaseFeature<TTag, TIdentifier, TEntity>>()
        );
    }
}

public static class TrackedDddBuilderExtensions
{
    extension<TTag, TIdentifier, TEntity>(TrackedDddBuilder<TTag, TIdentifier, TEntity, HardDeletionDatabaseEntityModule<TTag, TIdentifier, TEntity>> builder)
    where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
    where TIdentifier : struct
    {
        public TrackedDddBuilder<TTag, TIdentifier, TEntity, HardDeletionDatabaseEntityModule<TTag, TIdentifier, TEntity>> WithVersioningFeature()
        {
            builder.FeatureAggregate.Extensions.Add(Helper.VersionFeature<TTag, TIdentifier, TEntity>);
            builder.FeatureAggregate.Extensions.Add(Helper.VersionedTombstoneFeature<TTag, TIdentifier, TEntity>);

            return builder;
        }
    }

    extension<TTag, TIdentifier, TEntity>(TrackedDddBuilder<TTag, TIdentifier, TEntity, SoftDeletionDatabaseEntityModule<TTag, TIdentifier, TEntity>> builder)
    where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>, IEntityWithSoftDelete<TEntity>
    where TIdentifier : struct
    {
        public TrackedDddBuilder<TTag, TIdentifier, TEntity, SoftDeletionDatabaseEntityModule<TTag, TIdentifier, TEntity>> WithVersioningFeature()
        {
            builder.FeatureAggregate.Extensions.Add(Helper.VersionFeature<TTag, TIdentifier, TEntity>);
            builder.FeatureAggregate.Extensions.Add(Helper.VersionedTombstoneFeature<TTag, TIdentifier, TEntity>);

            return builder;
        }
    }
}
