using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.DependencyInjection.Core;

namespace Ukinee.Ddd.External.Api.Dsl;

public class RemoteDatasourceDefinition(Action<IServiceCollection> action, DeclarationPlace declarationPlace) : IExtensionNode, IRegistererNode
{
    public Action<IServiceCollection> Action { get; } = action;
    public DeclarationPlace DeclarationPlace { get; } = declarationPlace;

    public void Register(IServiceCollection serviceCollection, RegistrationPolicy policy)
    {
        Action?.Invoke(serviceCollection);
    }
}
