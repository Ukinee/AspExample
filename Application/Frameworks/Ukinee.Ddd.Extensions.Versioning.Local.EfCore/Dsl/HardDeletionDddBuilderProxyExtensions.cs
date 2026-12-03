using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Dsl;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.DependencyInjection.Extensions;
using Ukinee.Ddd.Extensions.Versioning.Contracts;
using Ukinee.Ddd.Extensions.Versioning.Domain;
using Ukinee.Ddd.Extensions.Versioning.Dsl;
using Ukinee.Ddd.Extensions.Versioning.EfCore.Services;
using Ukinee.Ddd.Extensions.Versioning.Local.Contracts;
using Ukinee.Ddd.Extensions.Versioning.Local.Implementations;
using Ukinee.Ddd.Local.Dsl;
using Ukinee.Ddd.Local.EfCore.Contracts;
using Ukinee.Ddd.Local.EfCore.Dsl;
using Ukinee.Ddd.Local.EfCore.Features;
using Ukinee.Ddd.Local.EfCore.Repositories;
using Ukinee.Ddd.Local.UseCases;
using Ukinee.Ddd.Local.UseCaseServices;

namespace Ukinee.Ddd.Extensions.Versioning.EfCore.Dsl;

public static class HardDeletionDddBuilderProxyExtensions
{
    extension<TTag, TIdentifier, TEntity>(HardDeletionDddBuilderProxy<TTag, TIdentifier, TEntity> proxy)
    where TIdentifier : struct, IEquatable<TIdentifier>
    where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
    {
        public HardDeletionDatabaseStorageEntityModule<TTag, TIdentifier, TEntity> RegisterWithReplicationSourceOfTruth(
            Func<ILocalDddIdentifierAccessValidatorBuilder<TTag, TIdentifier, TEntity, HardDeletionDatabaseStorageEntityModule<TTag, TIdentifier, TEntity>>,
                LocalStorageDddBuilder<TTag, TIdentifier, TEntity, HardDeletionDatabaseStorageEntityModule<TTag, TIdentifier, TEntity>>> dddConfigurator,
            string? methodName = null,
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0
        )
        {
            methodName ??= nameof(RegisterWithReplicationSourceOfTruth);
            var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);

            return proxy.ConfigureClean(ServiceLifetime.Scoped, Configure, methodName, filePath, lineNumber);

            void Configure(LocalStorageDddBuilder<TTag, TIdentifier, TEntity, HardDeletionDatabaseStorageEntityModule<TTag, TIdentifier, TEntity>> builder)
            {
                var tombstoneKey = VersioningConstants.VersioningFeature<TEntity, Tombstone<TIdentifier, TEntity>>();
                var tombstoneDef = builder.FeatureAggregate.GetOrCreate(tombstoneKey, declarationPlace);

                var simpleTombstoneKey = VersioningConstants.VersioningFeature<TEntity, SimpleTombstone<TIdentifier, TEntity>>();
                var simpleDef = builder.FeatureAggregate.GetOrCreate(simpleTombstoneKey, declarationPlace);

                var repositoryKey = DddConstants.Repository;
                var repositoryDef = builder.FeatureAggregate.GetOrCreate(repositoryKey, declarationPlace);

                tombstoneDef.AddService<TombstoneSyncDataReader<TIdentifier, TEntity>, ISyncDataReader<TIdentifier, TEntity, Tombstone<TIdentifier, TEntity>>>(
                    declarationPlace,
                    ServiceLifetime.Scoped
                );

                simpleDef.AddService<SimpleTombstoneSyncDataReader<TIdentifier, TEntity>, ISyncDataReader<TIdentifier, TEntity, SimpleTombstone<TIdentifier, TEntity>>>(
                    declarationPlace,
                    ServiceLifetime.Scoped
                );

                repositoryDef.AddService<TombstoneReader<TTag, TIdentifier, TEntity>, ITombstoneReader<TIdentifier, TEntity>>(
                    declarationPlace,
                    ServiceLifetime.Scoped
                );

                repositoryDef.AddService<DatabaseTombstoneRepository<TTag, TIdentifier, TEntity>, ITombstoneRepository<TIdentifier, TEntity>>(
                    declarationPlace,
                    ServiceLifetime.Scoped
                );

                builder.WithVersioningFeature();

                builder.SetRepository<DbService<TIdentifier, TEntity, TTag>>(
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
}
