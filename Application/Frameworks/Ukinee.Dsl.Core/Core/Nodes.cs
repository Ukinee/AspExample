using Microsoft.Extensions.DependencyInjection;

namespace Ukinee.Ddd.DependencyInjection.Core;

public interface INode
{
    public DeclarationPlace DeclarationPlace { get; }
}

public interface IOverridableNode : INode;

public interface IValidatorNode : INode
{
    public void Validate(IDiagnosticSink sink, RegistrationPolicy policy);
}

public interface IRegistererNode : INode
{
    public void Register(IServiceCollection serviceCollection, RegistrationPolicy policy);
}

public interface IExtensionNode : INode;

public interface IExtensibleNode : INode
{
    public List<IExtensionNode> Extensions { get; }
}

public class ActionRegistererNode(DeclarationPlace declarationPlace, Action<IServiceCollection> action) : IExtensionNode, IRegistererNode
{
    public DeclarationPlace DeclarationPlace { get; } = declarationPlace;

    public void Register(IServiceCollection serviceCollection, RegistrationPolicy policy)
    {
        action.Invoke(serviceCollection);
    }
}
