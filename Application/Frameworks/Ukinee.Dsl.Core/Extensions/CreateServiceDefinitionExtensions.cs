using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.DependencyInjection.Core;

namespace Ukinee.Ddd.DependencyInjection.Extensions;

public static class CreateServiceDefinitionExtensions
{
    extension(ServiceDefinition)
    {
        public static ServiceDefinition CreateTypeBased<TImplementation>(
            DeclarationPlace declarationPlace,
            ServiceLifetime serviceLifetime,
            params List<IInterfaceDefinition> interfaces
        )
        {
            var source = new TypeServiceSource<TImplementation>(serviceLifetime);

            return new ServiceDefinition(
                declarationPlace,
                source,
                interfaces
            );
        }

        public static ServiceDefinition Create<TImplementation, TInterface>(DeclarationPlace declarationPlace, ServiceLifetime serviceLifetime)
        where TImplementation : class, TInterface
        where TInterface : class
        {
            var definition = ServiceDefinition.CreateTypeBased<TImplementation>(declarationPlace, serviceLifetime);

            definition.AddInterface(new InterfaceDefinition<TImplementation, TInterface>(declarationPlace));

            return definition;
        }

        public static ServiceDefinition Create<TImplementation, TInterface1, TInterface2>(DeclarationPlace declarationPlace, ServiceLifetime serviceLifetime)
        where TImplementation : class, TInterface1, TInterface2
        where TInterface1 : class
        where TInterface2 : class
        {
            var definition = ServiceDefinition.CreateTypeBased<TImplementation>(declarationPlace, serviceLifetime);

            definition.AddInterface(new InterfaceDefinition<TImplementation, TInterface1>(declarationPlace));
            definition.AddInterface(new InterfaceDefinition<TImplementation, TInterface2>(declarationPlace));

            return definition;
        }

        public static ServiceDefinition Create<TImplementation, TInterface1, TInterface2, TInterface3>(DeclarationPlace declarationPlace, ServiceLifetime serviceLifetime)
        where TImplementation : class, TInterface1, TInterface2, TInterface3
        where TInterface1 : class
        where TInterface2 : class
        where TInterface3 : class
        {
            var definition = ServiceDefinition.CreateTypeBased<TImplementation>(declarationPlace, serviceLifetime);

            definition.AddInterface(new InterfaceDefinition<TImplementation, TInterface1>(declarationPlace));
            definition.AddInterface(new InterfaceDefinition<TImplementation, TInterface2>(declarationPlace));
            definition.AddInterface(new InterfaceDefinition<TImplementation, TInterface3>(declarationPlace));

            return definition;
        }

        public static ServiceDefinition Create<TImplementation, TInterface1, TInterface2, TInterface3, TInterface4>(
            DeclarationPlace declarationPlace,
            ServiceLifetime serviceLifetime
        )
        where TImplementation : class, TInterface1, TInterface2, TInterface3, TInterface4
        where TInterface1 : class
        where TInterface2 : class
        where TInterface3 : class
        where TInterface4 : class
        {
            var definition = ServiceDefinition.CreateTypeBased<TImplementation>(declarationPlace, serviceLifetime);

            definition.AddInterface(new InterfaceDefinition<TImplementation, TInterface1>(declarationPlace));
            definition.AddInterface(new InterfaceDefinition<TImplementation, TInterface2>(declarationPlace));
            definition.AddInterface(new InterfaceDefinition<TImplementation, TInterface3>(declarationPlace));
            definition.AddInterface(new InterfaceDefinition<TImplementation, TInterface4>(declarationPlace));

            return definition;
        }

        public static ServiceDefinition Create<TImplementation, TInterface1, TInterface2, TInterface3, TInterface4, TInterface5>(
            DeclarationPlace declarationPlace,
            ServiceLifetime serviceLifetime
        )
        where TImplementation : class, TInterface1, TInterface2, TInterface3, TInterface4, TInterface5
        where TInterface1 : class
        where TInterface2 : class
        where TInterface3 : class
        where TInterface4 : class
        where TInterface5 : class
        {
            var definition = ServiceDefinition.CreateTypeBased<TImplementation>(declarationPlace, serviceLifetime);

            definition.AddInterface(new InterfaceDefinition<TImplementation, TInterface1>(declarationPlace));
            definition.AddInterface(new InterfaceDefinition<TImplementation, TInterface2>(declarationPlace));
            definition.AddInterface(new InterfaceDefinition<TImplementation, TInterface3>(declarationPlace));
            definition.AddInterface(new InterfaceDefinition<TImplementation, TInterface4>(declarationPlace));
            definition.AddInterface(new InterfaceDefinition<TImplementation, TInterface5>(declarationPlace));

            return definition;
        }
    }
}
