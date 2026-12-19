using System.Diagnostics;
using System.Runtime.CompilerServices;
using Ukinee.Ddd.Common.Dsl;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Dsl.Core.Declarations;

namespace Ukinee.Ddd.Common.Storage.InMemory.Dsl;

public static class InMemoryModuleBuilderExtensions
{
    extension<TTag, TIdentifier, TEntity>(EntityDefinition<TTag, TIdentifier, TEntity> definition)
    where TIdentifier : struct, IEquatable<TIdentifier>
    where TEntity : class, IEntity<TIdentifier>
    {
        public EntityDefinition<TTag, TIdentifier, TEntity> InMemoryStoreContext(
            Action<InMemoryEntityModule<TTag, TIdentifier, TEntity>> contextConfigurator,
            string? methodName = null,
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0
        )
        {
            Debug.Assert(nameof(InMemoryStoreContext) == DslConstants.Core.Storage.InMemoryStoreContext);
            methodName ??= nameof(InMemoryStoreContext);
            var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
            var featureInformation = new FeatureInformation(DslConstants.Core.Storage.InMemory.Feature);
            var declarationContext = new DeclarationContext(declarationPlace, featureInformation);

            var inMemoryEntityModule = new InMemoryEntityModule<TTag, TIdentifier, TEntity>(declarationContext, definition);
            definition.Modules.Add(inMemoryEntityModule);

            contextConfigurator.Invoke(inMemoryEntityModule);

            return definition;
        }
    }
}
