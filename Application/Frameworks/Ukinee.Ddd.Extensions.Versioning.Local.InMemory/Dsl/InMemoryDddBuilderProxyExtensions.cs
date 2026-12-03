using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.DependencyInjection.Extensions;
using Ukinee.Ddd.Extensions.Versioning.Contracts;
using Ukinee.Ddd.Extensions.Versioning.Domain;
using Ukinee.Ddd.Extensions.Versioning.Local.Contracts;
using Ukinee.Ddd.Extensions.Versioning.Local.InMemory.Implementations;
using Ukinee.Ddd.Local.Dsl;
using Ukinee.Ddd.Local.InMemory.Dsl;
using Ukinee.Ddd.Local.UseCaseServices;

namespace Ukinee.Ddd.Extensions.Versioning.Local.InMemory.Dsl;

public static class InMemoryDddBuilderProxyExtensions
{
    extension<TTag, TIdentifier, TEntity>(InMemoryDddBuilderProxy<TTag, TIdentifier, TEntity> proxy)
    where TIdentifier : struct, IEquatable<TIdentifier>
    where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>
    {
        public InMemoryStorageEntityModule<TTag, TIdentifier, TEntity> RegisterReplicationLeaf(
            Func<ILocalDddIdentifierAccessValidatorBuilder<TTag, TIdentifier, TEntity, InMemoryStorageEntityModule<TTag, TIdentifier, TEntity>>,
                LocalStorageDddBuilder<TTag, TIdentifier, TEntity, InMemoryStorageEntityModule<TTag, TIdentifier, TEntity>>> dddConfigurator,
            string? methodName = null,
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0
        )
        {
            methodName ??= nameof(RegisterReplicationLeaf);

            var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);

            return proxy.ConfigureClean(ServiceLifetime.Scoped, Configure, methodName, filePath, lineNumber);

            void Configure(LocalStorageDddBuilder<TTag, TIdentifier, TEntity, InMemoryStorageEntityModule<TTag, TIdentifier, TEntity>> builder)
            {
                builder.SetReadonlyRepository<VersionedInMemoryReader<TIdentifier, TEntity, SimpleTombstone<TIdentifier, TEntity>>>(
                    ServiceLifetime.Singleton,
                    def =>
                    {
                        def.AddService<VersionedInMemoryState<TIdentifier, TEntity, SimpleTombstone<TIdentifier, TEntity>>>(
                            declarationPlace,
                            ServiceLifetime.Singleton
                        );

                        def.AddService<VersionedInMemoryCursorStore<TIdentifier, TEntity, SimpleTombstone<TIdentifier, TEntity>>, ICursorStore<TEntity>>(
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
