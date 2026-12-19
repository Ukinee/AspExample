using Microsoft.Extensions.DependencyInjection;
using Ukinee.Dsl.Core.Declarations;

namespace Ukinee.Dsl.Core.ServiceDefinitions;

public class ServiceDefinition : IDeclared
{
    private readonly List<IInterfaceDefinition> _interfaces = [];

    public ServiceDefinition(
        DeclarationContext declarationContext,
        ServiceSource serviceSource,
        List<IInterfaceDefinition> interfaces
    )
    {
        DeclarationContext = declarationContext;
        ServiceSource = serviceSource;

        // ThrowHelper.ThrowIfImplementationTypeIsAbstractOrInterface(declarationContext, ImplementationType);
        ThrowHelper.ThrowIfImplementationTypeIsOpenGeneric(declarationContext, ImplementationType);

        foreach (var interfaceDefinition in interfaces)
            AddInterface(interfaceDefinition);
    }

    public DeclarationContext DeclarationContext { get; }
    public ServiceSource ServiceSource { get; }
    public ServiceLifetime ServiceLifetime => ServiceSource.ServiceLifetime;
    public Type ImplementationType => ServiceSource.ImplementationType;

    public IReadOnlyCollection<IInterfaceDefinition> Interfaces => _interfaces;

    public void AddInterface(IInterfaceDefinition interfaceDefinition)
    {
        if (ImplementationType != interfaceDefinition.ImplementationType)
            throw new InternalDslException(DeclarationContext, $"{ImplementationType.Name} does not match");

        ThrowHelper.ThrowIfImplementationTypeInNotDerivedFromInterface(DeclarationContext, ImplementationType, interfaceDefinition.InterfaceType);

        _interfaces.Add(interfaceDefinition);
    }
}