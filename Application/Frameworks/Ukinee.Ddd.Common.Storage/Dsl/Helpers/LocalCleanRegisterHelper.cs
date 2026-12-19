using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Dsl.Core.Declarations;

namespace Ukinee.Ddd.Common.Storage.Dsl.Helpers;

public static class LocalCleanRegisterHelper
{
    public static TModule RegisterClean<TModule, TTag, TIdentifier, TEntity>(
        TModule module,
        bool throwOnTransaction,
        ServiceLifetime defaultServiceLifetime,
        Action<LocalStorageDddBuilder<TTag, TIdentifier, TEntity, TModule>> dddConfigurator,
        string? methodName,
        string filePath,
        int lineNumber,
        string featureKey
    )
    where TIdentifier : struct, IEquatable<TIdentifier>
    where TEntity : class, IEntity<TIdentifier>
    where TModule : LocalEntityModule<TTag, TIdentifier, TEntity>
    {
        methodName ??= nameof(RegisterClean);
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        var featureInformation = new FeatureInformation(featureKey);
        var declarationContext = new DeclarationContext(declarationPlace, featureInformation);

        var feature = new DddDefinition<TIdentifier, TEntity>(declarationContext, module);
        module.FeatureNodes.Add(feature);

        var builder = new LocalStorageDddBuilder<TTag, TIdentifier, TEntity, TModule>(
            module,
            feature,
            defaultServiceLifetime,
            throwOnTransaction,
            featureKey
        );

        dddConfigurator.Invoke(builder);

        return module;
    }
}
