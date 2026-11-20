using Microsoft.Extensions.DependencyInjection;

namespace Ukinee.Ddd.DependencyInjection.Core;

public partial record ModuleDefinition<TTag> : IBuildable
{
    public List<IBuildable> Contents { get; init; } = [];

    public void Build(RegistrationPolicy policy, IServiceCollection serviceCollection)
    {
        foreach (var entity in Contents)
            entity.Build(policy, serviceCollection);
    }
}

public static class ModuleBuilderExtensions
{
    public static ModuleBuilder<TTag> RegisterModule<TTag>(this IServiceCollection serviceCollection)
    {
        return new ModuleBuilder<TTag>(serviceCollection);
    }
}

public abstract record EntityDefinition<TTag, TIdentifier, TEntity> : IBuildable
{
    public List<Action<IServiceCollection>> Services { get; init; } = [];
    public List<IBuildable> Features { get; init; } = [];

    public void Build(RegistrationPolicy policy, IServiceCollection serviceCollection)
    {
        foreach (var action in Services)
            action(serviceCollection);

        foreach (var feature in Features)
            feature.Build(policy, serviceCollection);
    }
}