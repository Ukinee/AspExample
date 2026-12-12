using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Client.Synchronization.Contracts;
using Ukinee.Ddd.Client.Synchronization.Dsl;
using Ukinee.Ddd.Client.Synchronization.Storage.EfCore.Features;
using Ukinee.Ddd.Client.Synchronization.Storage.EfCore.Services;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Storage.Dsl;
using Ukinee.Ddd.Common.Storage.Dsl.Helpers;
using Ukinee.Ddd.Common.Storage.EfCore.Contracts;
using Ukinee.Ddd.Common.Storage.EfCore.Dsl;
using Ukinee.Ddd.Common.Storage.EfCore.Repositories;
using Ukinee.Ddd.Common.Storage.UseCaseServices;
using Ukinee.Ddd.Common.Synchronization.Dsl;
using Ukinee.Ddd.Common.Versioning.Contracts;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Dsl.Core.Core;
using Ukinee.Dsl.Core.Extensions;

namespace Ukinee.Ddd.Client.Synchronization.Storage.EfCore.Dsl.Helpers;

public static class SynchronizationLeafRegistererHelper
{
    public static TModule RegisterAsDatabaseSynchronizationLeaf<TModule, TTag, TIdentifier, TEntity>(
        TModule module,
        Action<SynchronizationLocalStorageDddBuilder<TTag, TIdentifier, TEntity, TModule>> accessConfiguratorBuilder,
        Action<LocalStorageDddBuilder<TTag, TIdentifier, TEntity, TModule>> internalBuilder,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TIdentifier : struct, IEquatable<TIdentifier>
    where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
    where TModule : LocalEntityModule<TTag, TIdentifier, TEntity>, IDatabaseStorageModuleNode
    {
        methodName ??= nameof(RegisterAsDatabaseSynchronizationLeaf);

        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
var declarationContext = new DeclarationContext(declarationPlace, null);
        SyncSotHelper.AddIfNotExists<TEntity>(module.Parent, declarationContext);
        module.Extensions.Add(new ClientSynchronizationStore(declarationContext));

        return LocalCleanRegisterHelper.RegisterClean<TModule, TTag, TIdentifier, TEntity>(module, ServiceLifetime.Scoped, Configure, methodName, filePath, lineNumber);

        void Configure(LocalStorageDddBuilder<TTag, TIdentifier, TEntity, TModule> builder)
        {
            builder.SetReadonlyRepository<DbService<TTag, TIdentifier, TEntity>>(null, null, methodName, filePath, lineNumber);
            builder.SetLocalReader<LocalReader<TIdentifier, TEntity>>(null, methodName, filePath, lineNumber);

            var syncDefinition = builder.FeatureAggregate.GetOrCreate(LocalDatabaseDddConstants.SyncCursor, declarationContext);

            syncDefinition.AddService<EntityCursorFeature<TTag, TIdentifier, TEntity>, IDatabaseFeature<TTag>>(
                declarationContext,
                ServiceLifetime.Singleton
            );

            syncDefinition.AddServiceIfImplementationNotExists<CursorStoreFeature<TTag>, IDatabaseFeature<TTag>>(
                declarationContext,
                ServiceLifetime.Singleton
            );

            syncDefinition.AddService<DatabaseCursorStore<TTag, TIdentifier, TEntity>, ICursorStore<TEntity>>(
                declarationContext,
                ServiceLifetime.Scoped
            );

            var accessOnlyBuilder = new SynchronizationLocalStorageDddBuilder<TTag, TIdentifier, TEntity, TModule>(builder);

            internalBuilder?.Invoke(builder);

            accessConfiguratorBuilder?.Invoke(accessOnlyBuilder);
        }
    }
}
