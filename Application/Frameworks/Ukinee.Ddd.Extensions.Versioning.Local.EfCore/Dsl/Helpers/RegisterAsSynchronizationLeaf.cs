using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.DependencyInjection.Extensions;
using Ukinee.Ddd.Extensions.Versioning.Contracts;
using Ukinee.Ddd.Extensions.Versioning.Dsl;
using Ukinee.Ddd.Extensions.Versioning.EfCore.Features;
using Ukinee.Ddd.Extensions.Versioning.EfCore.Services;
using Ukinee.Ddd.Extensions.Versioning.Local.Contracts;
using Ukinee.Ddd.Extensions.Versioning.Local.Dsl;
using Ukinee.Ddd.Local.Dsl;
using Ukinee.Ddd.Local.Dsl.Helpers;
using Ukinee.Ddd.Local.EfCore.Contracts;
using Ukinee.Ddd.Local.EfCore.Dsl;
using Ukinee.Ddd.Local.EfCore.Repositories;
using Ukinee.Ddd.Local.UseCaseServices;

namespace Ukinee.Ddd.Extensions.Versioning.EfCore.Dsl.Helpers;

public static class SynchronizationLeafRegistererHelper
{
    public static TModule RegisterAsDatabaseSynchronizationLeaf<TModule, TTag, TIdentifier, TEntity>(
        TModule module,
        Action<AccessOnlyLocalStorageDddBuilder<TTag, TIdentifier, TEntity, TModule>> accessConfiguratorBuilder,
        Action<LocalStorageDddBuilder<TTag, TIdentifier, TEntity, TModule>> internalBuilder,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TIdentifier : struct, IEquatable<TIdentifier>
    where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
    where TModule : LocalStorageEntityModule<TTag, TIdentifier, TEntity>, IDatabaseStorageModuleNode
    {
        methodName ??= nameof(RegisterAsDatabaseSynchronizationLeaf);

        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        SyncConsumerConsistencyValidatorHelper.AddIfNotExists<TTag, TIdentifier, TEntity>(module, declarationPlace);
        module.Extensions.Add(new ClientSynchronizationStore(declarationPlace));

        return LocalCleanRegisterHelper.RegisterClean<TModule, TTag, TIdentifier, TEntity>(module, ServiceLifetime.Scoped, Configure, methodName, filePath, lineNumber);

        void Configure(LocalStorageDddBuilder<TTag, TIdentifier, TEntity, TModule> builder)
        {
            builder.SetReadonlyRepository<DbService<TTag, TIdentifier, TEntity>>(null, null, methodName, filePath, lineNumber);
            builder.SetLocalReader<LocalReader<TIdentifier, TEntity>>(null, methodName, filePath, lineNumber);

            var syncDefinition = builder.FeatureAggregate.GetOrCreate(LocalDatabaseDddConstants.SyncCursor, declarationPlace);

            syncDefinition.AddService<EntityCursorFeature<TTag, TIdentifier, TEntity>, IDatabaseFeature<TTag>>(
                declarationPlace,
                ServiceLifetime.Singleton
            );

            syncDefinition.AddServiceIfImplementationNotExists<CursorStoreFeature<TTag>, IDatabaseFeature<TTag>>(
                declarationPlace,
                ServiceLifetime.Singleton
            );

            syncDefinition.AddService<DatabaseCursorStore<TTag, TIdentifier, TEntity>, ICursorStore<TEntity>>(
                declarationPlace,
                ServiceLifetime.Scoped
            );

            var accessOnlyBuilder = new AccessOnlyLocalStorageDddBuilder<TTag, TIdentifier, TEntity, TModule>(builder);

            internalBuilder?.Invoke(builder);

            accessConfiguratorBuilder?.Invoke(accessOnlyBuilder);
        }
    }
}
