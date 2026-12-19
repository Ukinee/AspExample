using Microsoft.Extensions.DependencyInjection;
using Ukinee.Dsl.Core.Declarations;

namespace Ukinee.Dsl.Core.ServiceDefinitions;

public interface IInterfaceDefinition
{
    public Type ImplementationType { get; }
    public Type InterfaceType { get; }

    public ServiceDescriptor ToServiceDescriptor(ServiceLifetime serviceLifetime);
}public record InterfaceDefinition<TImplementation, TInterface> : IInterfaceDefinition
where TImplementation : class, TInterface
where TInterface : class
{
    public InterfaceDefinition(DeclarationContext declarationContext)
    {
        ThrowHelper.ThrowIfImplementationTypeIsAbstractOrInterface(declarationContext, ImplementationType);
        ThrowHelper.ThrowIfImplementationTypeIsOpenGeneric(declarationContext, ImplementationType);
    }

    public Type ImplementationType => typeof(TImplementation);
    public Type InterfaceType => typeof(TInterface);

    public ServiceDescriptor ToServiceDescriptor(ServiceLifetime serviceLifetime)
    {
        return serviceLifetime switch {
            ServiceLifetime.Singleton => ServiceDescriptor.Singleton<TInterface, TImplementation>(sp => sp.GetRequiredService<TImplementation>()),
            ServiceLifetime.Scoped => ServiceDescriptor.Scoped<TInterface, TImplementation>(sp => sp.GetRequiredService<TImplementation>()),
            ServiceLifetime.Transient => ServiceDescriptor.Transient<TInterface, TImplementation>(sp => sp.GetRequiredService<TImplementation>()),
            _ => throw new ArgumentOutOfRangeException(nameof(serviceLifetime), serviceLifetime, null),
        };
    }
}