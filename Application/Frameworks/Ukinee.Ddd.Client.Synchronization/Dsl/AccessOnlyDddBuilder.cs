using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Storage.Authorization;
using Ukinee.Ddd.Common.Storage.Contracts;
using Ukinee.Ddd.Common.Storage.Dsl;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Dsl.Core.Core;
using Ukinee.Dsl.Core.Core.ServiceDefinitions;

namespace Ukinee.Ddd.Client.Synchronization.Dsl;

public class SynchronizationLocalStorageDddBuilder<TTag, TIdentifier, TEntity, TDefinition>(LocalStorageDddBuilder<TTag, TIdentifier, TEntity, TDefinition> innerBuilder)
    : ISynchronizationAccessExpressionProviderRegisterer<TTag, TIdentifier, TEntity, TDefinition>
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
where TDefinition : LocalEntityModule<TTag, TIdentifier, TEntity>
{
    SynchronizationLocalStorageDddBuilder<TTag, TIdentifier, TEntity, TDefinition> ISynchronizationAccessExpressionProviderRegisterer<TTag, TIdentifier, TEntity, TDefinition>.AllowAllAccess() =>
        (this as ISynchronizationAccessExpressionProviderRegisterer<TTag, TIdentifier, TEntity, TDefinition>).SetAccessExpressionProvider<AllowAllEntityAccessExpressionProvider<TIdentifier, TEntity>>();

    SynchronizationLocalStorageDddBuilder<TTag, TIdentifier, TEntity, TDefinition> ISynchronizationAccessExpressionProviderRegisterer<TTag, TIdentifier, TEntity, TDefinition>.DenyAllAccess() =>
        (this as ISynchronizationAccessExpressionProviderRegisterer<TTag, TIdentifier, TEntity, TDefinition>).SetAccessExpressionProvider<DenyAllEntityAccessExpressionProvider<TIdentifier, TEntity>>();

    SynchronizationLocalStorageDddBuilder<TTag, TIdentifier, TEntity, TDefinition> ISynchronizationAccessExpressionProviderRegisterer<TTag, TIdentifier, TEntity, TDefinition>.SetAccessExpressionProvider<TImplementation>(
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

    public SynchronizationLocalStorageDddBuilder<TTag, TIdentifier, TEntity, TDefinition> SetEntityTagger<TImplementation>(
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

public interface ISynchronizationAccessExpressionProviderRegisterer<TTag, TIdentifier, TEntity, TDefinition>
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
where TDefinition : LocalEntityModule<TTag, TIdentifier, TEntity>
{
    public SynchronizationLocalStorageDddBuilder<TTag, TIdentifier, TEntity, TDefinition> AllowAllAccess();
    public SynchronizationLocalStorageDddBuilder<TTag, TIdentifier, TEntity, TDefinition> DenyAllAccess();

    public SynchronizationLocalStorageDddBuilder<TTag, TIdentifier, TEntity, TDefinition> SetAccessExpressionProvider<TImplementation>(
        ServiceLifetime? lifetime = null,
        Action<ServiceFeatureDefinition>? extensions = null,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TImplementation : class, IEntityAccessExpressionProvider<TIdentifier, TEntity>;
}
