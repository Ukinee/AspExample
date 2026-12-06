using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Client.Synchronization.Contracts;
using Ukinee.Ddd.Client.Synchronization.Dsl;
using Ukinee.Ddd.Client.Synchronization.Storage.InMemory.Implementations;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Storage.Dsl;
using Ukinee.Ddd.Common.Storage.Dsl.Helpers;
using Ukinee.Ddd.Common.Storage.InMemory.Dsl;
using Ukinee.Ddd.Common.Storage.UseCaseServices;
using Ukinee.Ddd.Common.Synchronization.Dsl;
using Ukinee.Ddd.Common.Versioning.Contracts;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.DependencyInjection.Extensions;

namespace Ukinee.Ddd.Client.Synchronization.Storage.InMemory.Dsl;

public static class InMemoryDddBuilderProxyExtensions
{
    extension<TTag, TIdentifier, TEntity>(InMemoryDddBuilderProxy<TTag, TIdentifier, TEntity> proxy)
    where TIdentifier : struct, IEquatable<TIdentifier>
    where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
    {
        public InMemoryStorageEntityModule<TTag, TIdentifier, TEntity> RegisterAsSynchronizationLeaf(
            Func<ILocalDddIdentifierAccessValidatorBuilder<TTag, TIdentifier, TEntity, InMemoryStorageEntityModule<TTag, TIdentifier, TEntity>>,
                LocalStorageDddBuilder<TTag, TIdentifier, TEntity, InMemoryStorageEntityModule<TTag, TIdentifier, TEntity>>> dddConfigurator,
            string? methodName = null,
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0
        )
        {
            methodName ??= nameof(RegisterAsSynchronizationLeaf);

            var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
            SyncConsumerConsistencyValidatorHelper.AddIfNotExists<TTag, TIdentifier, TEntity>(proxy.Module, declarationPlace);
            proxy.Module.Extensions.Add(new ClientSynchronizationStore(declarationPlace));

            return LocalCleanRegisterHelper.RegisterClean<
                InMemoryStorageEntityModule<TTag, TIdentifier, TEntity>,
                TTag, TIdentifier, TEntity>(proxy.Module, ServiceLifetime.Scoped, Configure, methodName, filePath, lineNumber);

            void Configure(LocalStorageDddBuilder<TTag, TIdentifier, TEntity, InMemoryStorageEntityModule<TTag, TIdentifier, TEntity>> builder)
            {
                builder.SetReadonlyRepository<VersionedInMemoryReader<TIdentifier, TEntity>>(
                    ServiceLifetime.Singleton,
                    def =>
                    {
                        def.AddService<VersionedInMemoryState<TIdentifier, TEntity>>(
                            declarationPlace,
                            ServiceLifetime.Singleton
                        );

                        def.AddService<VersionedInMemoryCursorStore<TIdentifier, TEntity>, ICursorStore<TEntity>>(
                            declarationPlace,
                            ServiceLifetime.Singleton
                        );
                    },
                    methodName,
                    filePath,
                    lineNumber
                );

                builder.SetLocalReader<LocalReader<TIdentifier, TEntity>>(null, methodName, filePath, lineNumber);

                dddConfigurator.Invoke(builder);
            }
        }
    }
}
