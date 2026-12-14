using Microsoft.Extensions.DependencyInjection;
using Ukinee.Dsl.Core.Core.Visitors;

namespace Ukinee.Dsl.Core.Core;

public interface INode
{
    public DeclarationContext DeclarationContext { get; }
    public NodeTypes NodeType { get; }

    public void Accept(DslDiagnosticVisitor visitor);
    public void Accept(DslDebugViewVisitor visitor);
}

public interface ITraversableNode
{
    public IEnumerable<INode> Traverse();
}

public interface IOverridableNode : INode;

public interface IRegistererNode : INode
{
    public IEnumerable<Type> RegisteringInterfaces { get; }
    
    public void Register(IServiceCollection serviceCollection, RegistrationPolicy policy);
}

public interface IExtensionNode : INode;

public interface IExtensibleNode : INode
{
    public List<IExtensionNode> Extensions { get; }
}

public class ActionRegistererNode(DeclarationContext declarationContext, Action<IServiceCollection> action) : IExtensionNode, IRegistererNode
{
    public DeclarationContext DeclarationContext { get; } = declarationContext;
    public NodeTypes NodeType => NodeTypes.Extension | NodeTypes.Registerer;

    public IEnumerable<Type> RegisteringInterfaces { get; } = [];

    public void Register(IServiceCollection serviceCollection, RegistrationPolicy policy)
    {
        action.Invoke(serviceCollection);
    }

    public void Accept(DslDiagnosticVisitor visitor) { }

    public void Accept(DslDebugViewVisitor visitor)
    {
        visitor.Builder.AppendLine($"{visitor.Indentation} Action Registerer Node");
    }
}
