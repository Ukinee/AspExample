using Microsoft.Extensions.DependencyInjection;
using Ukinee.Dsl.Core.Core;
using Ukinee.Dsl.Core.Core.Visitors;

namespace Ukinee.Ddd.Common.Transport.HttpClient.Dsl;

public class RemoteDatasourceDefinition(Action<IServiceCollection> action, DeclarationContext declarationContext) :
    IExtensionNode,
    IRegistererNode
{
    public Action<IServiceCollection> Action { get; } = action;
    public DeclarationContext DeclarationContext { get; } = declarationContext;
    public NodeTypes NodeType => NodeTypes.Extension | NodeTypes.Registerer;

    public IEnumerable<Type> RegisteringInterfaces { get; } = [];

    public void Register(IServiceCollection serviceCollection, RegistrationPolicy policy)
    {
        Action?.Invoke(serviceCollection);
    }

    public void Accept(DslDiagnosticVisitor visitor)
    {
    }

    public void Accept(DslDebugViewVisitor visitor)
    {
        visitor.AddHeader(this);
    }
}
