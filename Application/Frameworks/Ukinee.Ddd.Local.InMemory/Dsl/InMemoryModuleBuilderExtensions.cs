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
        public EntityDefinition<TTag, TIdentifier, TEntity> InMemoryContext(
            Action<InMemoryEntityModule<TTag, TIdentifier, TEntity>> moduleConfigurator,
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0
        )
        {
            var declarationPlace = new DeclarationPlace(filePath, lineNumber);
            var inMemoryEntityModule = new InMemoryEntityModule<TTag, TIdentifier, TEntity>(declarationPlace);
            
            moduleConfigurator?.Invoke(inMemoryEntityModule);

            definition.AddChild(inMemoryEntityModule);

            return definition;
        }
    }
}
