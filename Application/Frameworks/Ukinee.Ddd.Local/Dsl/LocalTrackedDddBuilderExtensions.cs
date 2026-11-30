using System.Runtime.CompilerServices;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.Local.Authorization;

namespace Ukinee.Ddd.Local.Dsl;

public static class LocalTrackedDddBuilderExtensions
{
    extension<TTag, TIdentifier, TEntity, TModule>(ILocalDddIdentifierAccessValidatorBuilder<TTag, TIdentifier, TEntity, TModule> builder)
    where TEntity : class, IEntity<TIdentifier>
    where TIdentifier : struct, IEquatable<TIdentifier>
    where TModule : LocalStorageEntityModule<TTag, TIdentifier, TEntity>
    {
        public LocalStorageDddBuilder<TTag, TIdentifier, TEntity, TModule> AllowAllAccess(
            string? methodName = null,
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0
        )
        {
            methodName ??= nameof(AllowAllAccess);   
            return builder.SetAccessExpressionProvider<AllowAllEntityAccessExpressionProvider<TIdentifier, TEntity>>(null, null, methodName, filePath, lineNumber);
        }

        public LocalStorageDddBuilder<TTag, TIdentifier, TEntity, TModule> DenyAllAccess(
            string? methodName = null,
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0
        )
        {
            methodName ??= nameof(DenyAllAccess);   
            return builder.SetAccessExpressionProvider<DenyAllEntityAccessExpressionProvider<TIdentifier, TEntity>>(null, null, methodName, filePath, lineNumber);
        }
    }
}
