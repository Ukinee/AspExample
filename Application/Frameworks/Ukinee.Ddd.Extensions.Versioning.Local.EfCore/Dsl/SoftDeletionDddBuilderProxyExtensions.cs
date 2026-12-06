using System.Runtime.CompilerServices;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.EntityFeatures.Contracts;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.Extensions.Versioning.Contracts;
using Ukinee.Ddd.Extensions.Versioning.EfCore.Dsl.Helpers;
using Ukinee.Ddd.Extensions.Versioning.Local.Dsl;
using Ukinee.Ddd.Local.EfCore.Dsl;

namespace Ukinee.Ddd.Extensions.Versioning.EfCore.Dsl;

public static class SoftDeletionDddBuilderProxyExtensions
{
    extension<TTag, TIdentifier, TEntity>(SoftDeletionDddBuilderProxy<TTag, TIdentifier, TEntity> proxy)
    where TIdentifier : struct, IEquatable<TIdentifier>
    where TEntity : class, IEntity<TIdentifier>, IEntityWithVersion<TEntity>, IEntityWithSoftDelete<TEntity>
    {
        public SoftDeletionDatabaseStorageEntityModule<TTag, TIdentifier, TEntity> RegisterAsSynchronizationLeaf(
            Func<IAccessOnlyAccessExpressionProviderRegisterer<TTag, TIdentifier, TEntity, SoftDeletionDatabaseStorageEntityModule<TTag, TIdentifier, TEntity>>,
                AccessOnlyLocalStorageDddBuilder<TTag, TIdentifier, TEntity, SoftDeletionDatabaseStorageEntityModule<TTag, TIdentifier, TEntity>>> accessConfigurator,
            string? methodName = null,
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0
        )
        {
            methodName ??= nameof(RegisterAsSynchronizationLeaf);

            return SynchronizationLeafRegistererHelper.RegisterAsDatabaseSynchronizationLeaf<
                SoftDeletionDatabaseStorageEntityModule<TTag, TIdentifier, TEntity>,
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
