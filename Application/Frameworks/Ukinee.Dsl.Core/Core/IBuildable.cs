using Microsoft.Extensions.DependencyInjection;

namespace Ukinee.Ddd.DependencyInjection.Core;

public interface IBuildable
{
    public void Build(RegistrationPolicy policy, IServiceCollection serviceCollection);
}

public class ActionBuildable(Action<IServiceCollection> action) : IBuildable
{
    public void Build(RegistrationPolicy policy, IServiceCollection serviceCollection)
    {
        action(serviceCollection);
    }
}