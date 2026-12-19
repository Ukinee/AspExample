using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Client.Synchronization.Contracts;
using Ukinee.Ddd.Client.Synchronization.Dsl;
using Ukinee.Ddd.Client.Synchronization.Storage.InMemory.Implementations;
using Ukinee.Ddd.Common.Dsl;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Storage.Dsl;
using Ukinee.Ddd.Common.Storage.Dsl.Helpers;
using Ukinee.Ddd.Common.Storage.InMemory.Dsl;
using Ukinee.Ddd.Common.Storage.UseCaseServices;
using Ukinee.Ddd.Common.Synchronization.Domain;
using Ukinee.Ddd.Common.Synchronization.Dsl;
using Ukinee.Ddd.Common.Versioning.Contracts;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Dsl.Core.Declarations;
using Ukinee.Dsl.Core.Extensions;

namespace Ukinee.Ddd.Client.Synchronization.Storage.InMemory.Dsl;

public static class InMemoryDddBuilderProxyExtensions
{
    extension<TTag, TIdentifier, TEntity>(InMemoryDddBuilderProxy<TTag, TIdentifier, TEntity> proxy)
    where TIdentifier : struct, IEquatable<TIdentifier>
    where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
    {
        public InMemoryEntityModule<TTag, TIdentifier, TEntity> RegisterAsSynchronizationLeaf(
            Func<ISynchronizationAccessExpressionProviderRegisterer<TTag, TIdentifier, TEntity, InMemoryEntityModule<TTag, TIdentifier, TEntity>>,
                SynchronizationLocalStorageDddBuilder<TTag, TIdentifier, TEntity, InMemoryEntityModule<TTag, TIdentifier, TEntity>>> accessConfiguratorBuilder,
            string? methodName = null,
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0
        )
        {
            Debug.Assert(nameof(RegisterAsSynchronizationLeaf) == DslConstants.Extensions.Synchronization.Client.RegisterAsSynchronizationLeaf);
            methodName ??= nameof(RegisterAsSynchronizationLeaf);

            var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
            var featureInformation = new FeatureInformation(DslConstants.Extensions.Synchronization.Client.Feature);
            var declarationContext = new DeclarationContext(declarationPlace, featureInformation);
            SynchronizationSotRegisterer<TEntity>.TryAdd(proxy.Module.Parent, declarationContext);

            return LocalCleanRegisterHelper.RegisterClean<
                InMemoryEntityModule<TTag, TIdentifier, TEntity>,
                TTag, TIdentifier, TEntity>(proxy.Module, true, ServiceLifetime.Scoped, Configure, methodName, filePath, lineNumber, featureInformation.Key);

            void Configure(LocalStorageDddBuilder<TTag, TIdentifier, TEntity, InMemoryEntityModule<TTag, TIdentifier, TEntity>> builder)
            {
                builder.SetReadonlyRepository<VersionedInMemoryReader<TIdentifier, TEntity>>(
                    ServiceLifetime.Singleton,
                    def =>
                    {
                        def.AddService<VersionedInMemoryState<TIdentifier, TEntity>>(
                            declarationContext,
                            ServiceLifetime.Singleton
                        );

                        def.AddService<VersionedInMemoryCursorStore<TIdentifier, TEntity>, ICursorStore<TEntity>>(
                            declarationContext,
                            ServiceLifetime.Singleton
                        );

                        def.AddService<InMemorySyncTarget<TIdentifier, TEntity, SimpleTombstone<TIdentifier, TEntity>>,
                            ISyncTarget<TIdentifier, TEntity, SimpleTombstone<TIdentifier, TEntity>>>(
                            declarationContext,
                            ServiceLifetime.Singleton
                        );
                    },
                    methodName,
                    filePath,
                    lineNumber
                );

                builder.SetLocalReader<LocalReader<TIdentifier, TEntity>>(null, methodName, filePath, lineNumber);

                var accessOnlyBuilder = new SynchronizationLocalStorageDddBuilder<TTag, TIdentifier, TEntity, InMemoryEntityModule<TTag, TIdentifier, TEntity>>(builder);

                accessConfiguratorBuilder?.Invoke(accessOnlyBuilder);
            }
        }
    }
}
