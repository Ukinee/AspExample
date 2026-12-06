using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.Local.Authorization;
using Ukinee.Ddd.Local.Contracts;
using Ukinee.Ddd.Local.Dsl;

namespace Ukinee.Ddd.Extensions.Versioning.Local.Dsl;

public class AccessOnlyLocalStorageDddBuilder<TTag, TIdentifier, TEntity, TDefinition>(LocalStorageDddBuilder<TTag, TIdentifier, TEntity, TDefinition> innerBuilder)
    : IAccessOnlyAccessExpressionProviderRegisterer<TTag, TIdentifier, TEntity, TDefinition>
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
where TDefinition : LocalStorageEntityModule<TTag, TIdentifier, TEntity>
{
    AccessOnlyLocalStorageDddBuilder<TTag, TIdentifier, TEntity, TDefinition> IAccessOnlyAccessExpressionProviderRegisterer<TTag, TIdentifier, TEntity, TDefinition>.AllowAllAccess() =>
        (this as IAccessOnlyAccessExpressionProviderRegisterer<TTag, TIdentifier, TEntity, TDefinition>).SetAccessExpressionProvider<AllowAllEntityAccessExpressionProvider<TIdentifier, TEntity>>();

    AccessOnlyLocalStorageDddBuilder<TTag, TIdentifier, TEntity, TDefinition> IAccessOnlyAccessExpressionProviderRegisterer<TTag, TIdentifier, TEntity, TDefinition>.DenyAllAccess() =>
        (this as IAccessOnlyAccessExpressionProviderRegisterer<TTag, TIdentifier, TEntity, TDefinition>).SetAccessExpressionProvider<DenyAllEntityAccessExpressionProvider<TIdentifier, TEntity>>();

    AccessOnlyLocalStorageDddBuilder<TTag, TIdentifier, TEntity, TDefinition> IAccessOnlyAccessExpressionProviderRegisterer<TTag, TIdentifier, TEntity, TDefinition>.SetAccessExpressionProvider<TImplementation>(
        ServiceLifetime? lifetime,
        Action<ServiceFeatureDefinition>? extensions,
        string? methodName,
        string filePath,
        int lineNumber
    )
    {
        (innerBuilder as ILocalDddIdentifierAccessValidatorBuilder<TTag, TIdentifier, TEntity, TDefinition>).SetAccessExpressionProvider<TImplementation>(
            lifetime,
            extensions,
            methodName,
            filePath,
            lineNumber
        );

        return this;
    }

    public AccessOnlyLocalStorageDddBuilder<TTag, TIdentifier, TEntity, TDefinition> SetEntityTagger<TImplementation>(
        ServiceLifetime? lifetime = null,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TImplementation : class, IEntityAccessTagger<TIdentifier, TEntity>
    {
        innerBuilder.SetEntityTagger<TImplementation>(lifetime, methodName, filePath, lineNumber);

        return this;
    }
}

public interface IAccessOnlyAccessExpressionProviderRegisterer<TTag, TIdentifier, TEntity, TDefinition>
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
where TDefinition : LocalStorageEntityModule<TTag, TIdentifier, TEntity>
{
    public AccessOnlyLocalStorageDddBuilder<TTag, TIdentifier, TEntity, TDefinition> AllowAllAccess();
    public AccessOnlyLocalStorageDddBuilder<TTag, TIdentifier, TEntity, TDefinition> DenyAllAccess();

    public AccessOnlyLocalStorageDddBuilder<TTag, TIdentifier, TEntity, TDefinition> SetAccessExpressionProvider<TImplementation>(
        ServiceLifetime? lifetime = null,
        Action<ServiceFeatureDefinition>? extensions = null,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TImplementation : class, IEntityAccessExpressionProvider<TIdentifier, TEntity>;
}
