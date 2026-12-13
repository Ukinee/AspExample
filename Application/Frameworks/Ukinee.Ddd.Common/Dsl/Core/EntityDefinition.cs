using System.Text;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Dsl.Core.Core;

namespace Ukinee.Ddd.Common.Dsl.Core;

public sealed class EntityDefinition<TTag, TIdentifier, TEntity>(ModuleDefinition<TTag> moduleDefinition, DeclarationContext declarationContext) : IEntityDefinitionNode
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
{
    public DeclarationContext DeclarationContext { get; } = declarationContext;
    public IModuleDefinitionNode Parent { get; } = moduleDefinition;

    public List<IExtensionNode> Extensions { get; } = [];
    public List<IEntityModuleNode> Modules { get; } = [];

    public IEnumerable<INode> Traverse()
    {
        yield return this;

        foreach (var moduleNode in Modules)
        foreach (var node in moduleNode.Traverse())
            yield return node;

        foreach (var extensionNode in Extensions)
            yield return extensionNode;
    }

    public string ToStructuredString(TraversalContext context)
    {
        using (context.ContextScope(DeclarationContext))
        {
            var builder = new StringBuilder();

            context.AddHeader(this, builder);

            using (context.IndentationScope())
            {
                context.AddEnumeration("Modules", Modules, builder, false);
                context.AddEnumeration("Extensions", Extensions, builder, false);
            }

            return builder.ToString();
        }
    }
}
