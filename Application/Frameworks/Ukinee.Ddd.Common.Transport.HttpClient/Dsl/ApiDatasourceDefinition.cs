using Microsoft.Extensions.DependencyInjection;
using Ukinee.Dsl.Core;
using Ukinee.Dsl.Core.Declarations;
using Ukinee.Dsl.Core.Visitors;

namespace Ukinee.Ddd.Common.Transport.HttpClient.Dsl;

public class ApiDatasourceDefinition(Action<IServiceCollection> action, DeclarationContext declarationContext) :
    IExtensionNode,
    IRegistererNode
{
    public Action<IServiceCollection> Action { get; } = action;
    public DeclarationContext DeclarationContext { get; } = declarationContext;
    public VisitorNodeTypes VisitorNodeType => VisitorNodeTypes.Extension | VisitorNodeTypes.Registerer;

    public IEnumerable<Type> RegisteringTypes { get; } = [];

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
