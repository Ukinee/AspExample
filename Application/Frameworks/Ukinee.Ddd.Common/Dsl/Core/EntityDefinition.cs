using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.DependencyInjection.Core;

namespace Ukinee.Ddd.Common.Dsl.Core;

public sealed class EntityDefinition<TTag, TIdentifier, TEntity>(ModuleDefinition<TTag> moduleDefinition, DeclarationPlace declarationPlace) : IEntityDefinitionNode
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
{
    public DeclarationPlace DeclarationPlace { get; } = declarationPlace;
    public IModuleDefinitionNode Parent { get; } = moduleDefinition;

    public List<IExtensionNode> Extensions { get; } = [];
    public List<IEntityModuleNode> Modules { get; } = [];
    public List<IValidatorNode> CrossModuleValidators { get; } = [];

    public IEnumerable<INode> Traverse()
    {
        foreach (var moduleNode in Modules)
        {
            yield return moduleNode;

            foreach (var node in moduleNode.Traverse())
                yield return node;
        }

        foreach (var extensionNode in Extensions)
            yield return extensionNode;

        foreach (var validatorNode in CrossModuleValidators)
            yield return validatorNode;
    }
}
