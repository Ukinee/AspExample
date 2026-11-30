using System.Runtime.CompilerServices;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.DependencyInjection.Core;

namespace Ukinee.Ddd.Local.InMemory.Dsl;

public static class InMemoryModuleBuilderExtensions
{
    extension<TTag, TIdentifier, TEntity>(EntityDefinition<TTag, TIdentifier, TEntity> definition)
    where TIdentifier : struct, IEquatable<TIdentifier>
    where TEntity : class, IEntity<TIdentifier>
    {
        public EntityDefinition<TTag, TIdentifier, TEntity> InMemoryStoreContext(
            Action<InMemoryStorageEntityModule<TTag, TIdentifier, TEntity>> moduleConfigurator,
            string? methodName = null,
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0
        )
        {
            methodName ??= nameof(InMemoryStoreContext);
            var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
            var inMemoryEntityModule = new InMemoryStorageEntityModule<TTag, TIdentifier, TEntity>(declarationPlace);

            moduleConfigurator.Invoke(inMemoryEntityModule);

            definition.Add(inMemoryEntityModule);

            return definition;
        }
    }
}
