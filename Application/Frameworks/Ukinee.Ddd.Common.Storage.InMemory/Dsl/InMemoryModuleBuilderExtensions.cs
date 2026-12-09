using System.Runtime.CompilerServices;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Dsl.Core.Core;

namespace Ukinee.Ddd.Common.Storage.InMemory.Dsl;

public static class InMemoryModuleBuilderExtensions
{
    extension<TTag, TIdentifier, TEntity>(EntityDefinition<TTag, TIdentifier, TEntity> definition)
    where TIdentifier : struct, IEquatable<TIdentifier>
    where TEntity : class, IEntity<TIdentifier>
    {
        public EntityDefinition<TTag, TIdentifier, TEntity> InMemoryStoreContext(
            Action<InMemoryStorageEntityModule<TTag, TIdentifier, TEntity>> contextConfigurator,
            string? methodName = null,
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0
        )
        {
            methodName ??= nameof(InMemoryStoreContext);
            var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
            
            var inMemoryEntityModule = new InMemoryStorageEntityModule<TTag, TIdentifier, TEntity>(declarationPlace, definition);
            definition.Modules.Add(inMemoryEntityModule);

            contextConfigurator.Invoke(inMemoryEntityModule);


            return definition;
        }
    }
}
