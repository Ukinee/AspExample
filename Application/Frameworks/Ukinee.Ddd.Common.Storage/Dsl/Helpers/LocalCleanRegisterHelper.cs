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
        ServiceLifetime defaultServiceLifetime,
        Action<LocalStorageDddBuilder<TTag, TIdentifier, TEntity, TModule>> dddConfigurator,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TIdentifier : struct, IEquatable<TIdentifier>
    where TEntity : class, IEntity<TIdentifier>
    where TModule : LocalEntityModule<TTag, TIdentifier, TEntity>
    {
        methodName ??= nameof(RegisterClean);
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
var declarationContext = new DeclarationContext(declarationPlace, null);

        var feature = new DddDefinition<TIdentifier, TEntity>(declarationContext, module);
        module.FeatureNodes.Add(feature);

        var builder = new LocalStorageDddBuilder<TTag, TIdentifier, TEntity, TModule>(
            module,
            feature,
            defaultServiceLifetime,
            false
        );

        dddConfigurator.Invoke(builder);

        return module;
    }
}
