using Microsoft.Extensions.DependencyInjection;

namespace Ukinee.Dsl.Core.Core.ServiceDefinitions;

public abstract record ServiceSource(ServiceLifetime ServiceLifetime, Type ImplementationType)
{
    public abstract ServiceDescriptor Describe();
}

public record InstanceServiceSource<TInstance>(TInstance Instance) : ServiceSource(ServiceLifetime.Singleton, typeof(TInstance))
where TInstance : class
{
    public override ServiceDescriptor Describe() =>
        ServiceDescriptor.Singleton(Instance);
}

public record ReferenceServiceSource<TSource, TTarget>(ServiceLifetime ServiceLifetime) : ServiceSource(ServiceLifetime, typeof(TTarget))
where TTarget : class
where TSource : class, TTarget
{
    public override ServiceDescriptor Describe() =>
        ServiceLifetime switch {
            ServiceLifetime.Singleton => ServiceDescriptor.Singleton<TTarget, TSource>(sp => sp.GetRequiredService<TSource>()),
            ServiceLifetime.Scoped => ServiceDescriptor.Scoped<TTarget, TSource>(sp => sp.GetRequiredService<TSource>()),
            ServiceLifetime.Transient => ServiceDescriptor.Transient<TTarget, TSource>(sp => sp.GetRequiredService<TSource>()),
            _ => throw new ArgumentOutOfRangeException(nameof(ServiceLifetime), ServiceLifetime, null),
        };
}

public record TypeServiceSource<TType>(ServiceLifetime ServiceLifetime) : ServiceSource(ServiceLifetime, typeof(TType))
{
    public override ServiceDescriptor Describe() =>
        ServiceDescriptor.Describe(ImplementationType, ImplementationType, ServiceLifetime);
}
