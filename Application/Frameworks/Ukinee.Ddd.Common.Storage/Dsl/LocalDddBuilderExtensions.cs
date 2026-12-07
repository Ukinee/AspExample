using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Storage.Authorization;
using Ukinee.Ddd.DependencyInjection.Core;

namespace Ukinee.Ddd.Common.Storage.Dsl;

public static class LocalDddBuilderExtensions
{
    extension<TTag, TIdentifier, TEntity, TModule>(LocalStorageDddBuilder<TTag, TIdentifier, TEntity, TModule> builder)
    where TEntity : class, IEntity<TIdentifier>
    where TIdentifier : struct, IEquatable<TIdentifier>
    where TModule : LocalStorageEntityModule<TTag, TIdentifier, TEntity>
    {
        public LocalStorageDddBuilder<TTag, TIdentifier, TEntity, TModule> AllowAllTagger(
            string? methodName = null,
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0
        )
        {
            methodName ??= nameof(AllowAllAccess);

            var typedBuilder = builder.SetEntityTagger<AllowAllEntityAccessTagger<TIdentifier, TEntity>>(
                ServiceLifetime.Singleton,
                methodName,
                filePath,
                lineNumber
            );

            return typedBuilder;
        }

        public LocalStorageDddBuilder<TTag, TIdentifier, TEntity, TModule> DenyAllTagger(
            string? methodName = null,
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0
        )
        {
            methodName ??= nameof(DenyAllAccess);

            var typedBuilder = builder.SetEntityTagger<DenyAllEntityAccessTagger<TIdentifier, TEntity>>(
                ServiceLifetime.Singleton,
                methodName,
                filePath,
                lineNumber
            );

            return typedBuilder;
        }
    }
    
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

            var typedBuilder = builder.SetAccessExpressionProvider<AllowAllEntityAccessExpressionProvider<TIdentifier, TEntity>>(
                ServiceLifetime.Singleton,
                null,
                methodName,
                filePath,
                lineNumber
            );

            return typedBuilder;
        }

        public LocalStorageDddBuilder<TTag, TIdentifier, TEntity, TModule> DenyAllAccess(
            string? methodName = null,
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0
        )
        {
            methodName ??= nameof(DenyAllAccess);

            var typedBuilder = builder.SetAccessExpressionProvider<DenyAllEntityAccessExpressionProvider<TIdentifier, TEntity>>(
                ServiceLifetime.Singleton,
                null,
                methodName,
                filePath,
                lineNumber
            );

            return typedBuilder;
        }
    }
}
