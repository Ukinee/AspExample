using System.Diagnostics;
using System.Runtime.CompilerServices;
using Ukinee.Ddd.Client.Synchronization.Dsl;
using Ukinee.Ddd.Client.Synchronization.Storage.EfCore.Dsl.Helpers;
using Ukinee.Ddd.Common.Dsl;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.EntityFeatures;
using Ukinee.Ddd.Common.Storage.EfCore.Dsl;
using Ukinee.Ddd.Common.Versioning.Contracts;
using Ukinee.Ddd.DependencyInjection.Core;

namespace Ukinee.Ddd.Client.Synchronization.Storage.EfCore.Dsl;

public static class SoftDeletionDddBuilderProxyExtensions
{
    extension<TTag, TIdentifier, TEntity>(SoftDeletionDddBuilderProxy<TTag, TIdentifier, TEntity> proxy)
    where TIdentifier : struct, IEquatable<TIdentifier>
    where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>, IEntityWithSoftDelete<TEntity>
    {
        public SoftDeletionDatabaseEntityModule<TTag, TIdentifier, TEntity> RegisterAsSynchronizationLeaf(
            Func<ISynchronizationAccessExpressionProviderRegisterer<TTag, TIdentifier, TEntity, SoftDeletionDatabaseEntityModule<TTag, TIdentifier, TEntity>>,
                SynchronizationLocalStorageDddBuilder<TTag, TIdentifier, TEntity, SoftDeletionDatabaseEntityModule<TTag, TIdentifier, TEntity>>> accessConfigurator,
            string? methodName = null,
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0
        )
        {
            Debug.Assert(nameof(RegisterAsSynchronizationLeaf) == DslConstants.Extensions.Synchronization.Client.RegisterAsSynchronizationLeaf);
            methodName ??= nameof(RegisterAsSynchronizationLeaf);

            return SynchronizationLeafRegistererHelper.RegisterAsDatabaseSynchronizationLeaf<
                SoftDeletionDatabaseEntityModule<TTag, TIdentifier, TEntity>,
                TTag, TIdentifier, TEntity>(
                proxy.Module,
                accessBuilder => accessConfigurator?.Invoke(accessBuilder),
                _ => { },
                methodName,
                filePath,
                lineNumber
            );
        }
    }
}
