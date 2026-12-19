using System.Text;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Dsl.Core;
using Ukinee.Dsl.Core.Declarations;
using Ukinee.Dsl.Core.Visitors;

namespace Ukinee.Ddd.Common.Dsl.Core;

public sealed class EntityDefinition<TTag, TIdentifier, TEntity>(ModuleDefinition<TTag> moduleDefinition, DeclarationContext declarationContext) : IEntityDefinitionNode
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
{
    public DeclarationContext DeclarationContext { get; } = declarationContext;
    public IModuleDefinitionNode Parent { get; } = moduleDefinition;
    public VisitorNodeTypes VisitorNodeType => VisitorNodeTypes.EntityDefinition;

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

    public void Accept(DslDiagnosticVisitor visitor)
    {
        visitor.Visit(Modules);
        visitor.Visit(Extensions);
    }

    public void Accept(DslDebugViewVisitor visitor)
    {
        visitor.AddHeader(this);

        using (visitor.IndentationScope())
        {
            visitor.AddEnumeration("Modules", Modules, false);
            visitor.AddEnumeration("Extensions", Extensions, false);
        }
    }
}
