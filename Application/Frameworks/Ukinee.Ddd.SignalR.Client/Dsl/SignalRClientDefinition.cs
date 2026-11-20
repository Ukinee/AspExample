using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.DependencyInjection.Utils;

namespace Ukinee.Ddd.SignalR.Client.Dsl;

public class SignalRClientDefinition : IBuildable
{
    public List<ServiceDescriptor> Registerers { get; } = [];

    public void Build(RegistrationPolicy policy, IServiceCollection serviceCollection)
    {
        PayloadHelper.AddFiltered(serviceCollection, policy, Registerers);
    }
}
