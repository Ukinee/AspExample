using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.DependencyInjection.Core;

namespace Ukinee.Ddd.External.Api.Dsl;

public class RemoteDatasourceDefinition(Action<IServiceCollection> action, DeclarationPlace declarationPlace) : EmptyDslNode(declarationPlace)
{
    public Action<IServiceCollection> Action { get; } = action;
    
    public override void Register(IServiceCollection serviceCollection, RegistrationPolicy policy)
    {
        Action?.Invoke(serviceCollection);
    }
}
