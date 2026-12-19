using Microsoft.Extensions.DependencyInjection;
using Ukinee.Dsl.Core.Declarations;
using Ukinee.Dsl.Core.ServiceDefinitions;

namespace Ukinee.Dsl.Core.Extensions;

public static class CreateServiceDefinitionExtensions
{
    extension(ServiceDefinition)
    {
        public static ServiceDefinition CreateTypeBased<TImplementation>(
            DeclarationContext declarationContext,
            ServiceLifetime serviceLifetime,
            params List<IInterfaceDefinition> interfaces
        )
        {
            var source = new TypeServiceSource<TImplementation>(serviceLifetime);

            return new ServiceDefinition(
                declarationContext,
                source,
                interfaces
            );
        }

        public static ServiceDefinition Create<TImplementation, TInterface>(DeclarationContext declarationContext, ServiceLifetime serviceLifetime)
        where TImplementation : class, TInterface
        where TInterface : class
        {
            var definition = ServiceDefinition.CreateTypeBased<TImplementation>(declarationContext, serviceLifetime);

            definition.AddInterface(new InterfaceDefinition<TImplementation, TInterface>(declarationContext));

            return definition;
        }

        public static ServiceDefinition Create<TImplementation, TInterface1, TInterface2>(DeclarationContext declarationContext, ServiceLifetime serviceLifetime)
        where TImplementation : class, TInterface1, TInterface2
        where TInterface1 : class
        where TInterface2 : class
        {
            var definition = ServiceDefinition.CreateTypeBased<TImplementation>(declarationContext, serviceLifetime);

            definition.AddInterface(new InterfaceDefinition<TImplementation, TInterface1>(declarationContext));
            definition.AddInterface(new InterfaceDefinition<TImplementation, TInterface2>(declarationContext));

            return definition;
        }

        public static ServiceDefinition Create<TImplementation, TInterface1, TInterface2, TInterface3>(DeclarationContext declarationContext, ServiceLifetime serviceLifetime)
        where TImplementation : class, TInterface1, TInterface2, TInterface3
        where TInterface1 : class
        where TInterface2 : class
        where TInterface3 : class
        {
            var definition = ServiceDefinition.CreateTypeBased<TImplementation>(declarationContext, serviceLifetime);

            definition.AddInterface(new InterfaceDefinition<TImplementation, TInterface1>(declarationContext));
            definition.AddInterface(new InterfaceDefinition<TImplementation, TInterface2>(declarationContext));
            definition.AddInterface(new InterfaceDefinition<TImplementation, TInterface3>(declarationContext));

            return definition;
        }

        public static ServiceDefinition Create<TImplementation, TInterface1, TInterface2, TInterface3, TInterface4>(
            DeclarationContext declarationContext,
            ServiceLifetime serviceLifetime
        )
        where TImplementation : class, TInterface1, TInterface2, TInterface3, TInterface4
        where TInterface1 : class
        where TInterface2 : class
        where TInterface3 : class
        where TInterface4 : class
        {
            var definition = ServiceDefinition.CreateTypeBased<TImplementation>(declarationContext, serviceLifetime);

            definition.AddInterface(new InterfaceDefinition<TImplementation, TInterface1>(declarationContext));
            definition.AddInterface(new InterfaceDefinition<TImplementation, TInterface2>(declarationContext));
            definition.AddInterface(new InterfaceDefinition<TImplementation, TInterface3>(declarationContext));
            definition.AddInterface(new InterfaceDefinition<TImplementation, TInterface4>(declarationContext));

            return definition;
        }

        public static ServiceDefinition Create<TImplementation, TInterface1, TInterface2, TInterface3, TInterface4, TInterface5>(
            DeclarationContext declarationContext,
            ServiceLifetime serviceLifetime
        )
        where TImplementation : class, TInterface1, TInterface2, TInterface3, TInterface4, TInterface5
        where TInterface1 : class
        where TInterface2 : class
        where TInterface3 : class
        where TInterface4 : class
        where TInterface5 : class
        {
            var definition = ServiceDefinition.CreateTypeBased<TImplementation>(declarationContext, serviceLifetime);

            definition.AddInterface(new InterfaceDefinition<TImplementation, TInterface1>(declarationContext));
            definition.AddInterface(new InterfaceDefinition<TImplementation, TInterface2>(declarationContext));
            definition.AddInterface(new InterfaceDefinition<TImplementation, TInterface3>(declarationContext));
            definition.AddInterface(new InterfaceDefinition<TImplementation, TInterface4>(declarationContext));
            definition.AddInterface(new InterfaceDefinition<TImplementation, TInterface5>(declarationContext));

            return definition;
        }
    }
}
