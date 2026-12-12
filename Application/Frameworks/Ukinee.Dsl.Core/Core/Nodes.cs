using Microsoft.Extensions.DependencyInjection;

namespace Ukinee.Dsl.Core.Core;

public interface INode
{
    public DeclarationContext DeclarationContext { get; }

    public string ToStructuredString(TraversalContext context);
}

public interface IOverridableNode : INode;

public interface IRegistererNode : INode
{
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

    public void Register(IServiceCollection serviceCollection, RegistrationPolicy policy)
    {
        action.Invoke(serviceCollection);
    }

    public string ToStructuredString(TraversalContext context)
    {
        using (context.ContextScope(DeclarationContext))
        {
            return $"{context.Indentation} Action Registerer Node";
        }
    }
}
