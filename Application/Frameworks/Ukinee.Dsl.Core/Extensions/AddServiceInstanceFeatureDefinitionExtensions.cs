using Ukinee.Dsl.Core.Declarations;
using Ukinee.Dsl.Core.ServiceDefinitions;

namespace Ukinee.Dsl.Core.Extensions;

public static class AddServiceInstanceFeatureDefinitionExtensions
{
    extension(ServiceFeatureDefinition serviceFeature)
    {
        public ServiceFeatureDefinition AddService<TImplementation>(
            TImplementation instance,
            DeclarationContext declarationContext,
            params List<IInterfaceDefinition> interfaces
        )
        where TImplementation : class
        {
            var source = new InstanceServiceSource<TImplementation>(instance);

            var definition = new ServiceDefinition(declarationContext, source, interfaces);

            serviceFeature.Services.Add(definition);

            return serviceFeature;
        }

        public ServiceFeatureDefinition AddService<TImplementation, TInterface>(TImplementation instance, DeclarationContext declarationContext)
        where TImplementation : class, TInterface
        where TInterface : class
        {
            return serviceFeature.AddService(
                instance,
                declarationContext,
                new InterfaceDefinition<TImplementation, TInterface>(declarationContext)
            );
        }

        public ServiceFeatureDefinition AddService<TImplementation, TInterface1, TInterface2>(TImplementation instance, DeclarationContext declarationContext)
        where TImplementation : class, TInterface1, TInterface2
        where TInterface1 : class
        where TInterface2 : class
        {
            return serviceFeature.AddService(
                instance,
                declarationContext,
                new InterfaceDefinition<TImplementation, TInterface1>(declarationContext),
                new InterfaceDefinition<TImplementation, TInterface2>(declarationContext)
            );
        }

        public ServiceFeatureDefinition AddService<TImplementation, TInterface1, TInterface2, TInterface3>(TImplementation instance, DeclarationContext declarationContext)
        where TImplementation : class, TInterface1, TInterface2, TInterface3
        where TInterface1 : class
        where TInterface2 : class
        where TInterface3 : class
        {
            return serviceFeature.AddService(
                instance,
                declarationContext,
                new InterfaceDefinition<TImplementation, TInterface1>(declarationContext),
                new InterfaceDefinition<TImplementation, TInterface2>(declarationContext),
                new InterfaceDefinition<TImplementation, TInterface3>(declarationContext)
            );
        }

        public ServiceFeatureDefinition AddService<TImplementation, TInterface1, TInterface2, TInterface3, TInterface4>(TImplementation instance, DeclarationContext declarationContext)
        where TImplementation : class, TInterface1, TInterface2, TInterface3, TInterface4
        where TInterface1 : class
        where TInterface2 : class
        where TInterface3 : class
        where TInterface4 : class
        {
            return serviceFeature.AddService(
                instance,
                declarationContext,
                new InterfaceDefinition<TImplementation, TInterface1>(declarationContext),
                new InterfaceDefinition<TImplementation, TInterface2>(declarationContext),
                new InterfaceDefinition<TImplementation, TInterface3>(declarationContext),
                new InterfaceDefinition<TImplementation, TInterface4>(declarationContext)
            );
        }

        public ServiceFeatureDefinition AddService<TImplementation, TInterface1, TInterface2, TInterface3, TInterface4, TInterface5>(
            TImplementation instance,
            DeclarationContext declarationContext
        )
        where TImplementation : class, TInterface1, TInterface2, TInterface3, TInterface4, TInterface5
        where TInterface1 : class
        where TInterface2 : class
        where TInterface3 : class
        where TInterface4 : class
        where TInterface5 : class
        {
            return serviceFeature.AddService(
                instance,
                declarationContext,
                new InterfaceDefinition<TImplementation, TInterface1>(declarationContext),
                new InterfaceDefinition<TImplementation, TInterface2>(declarationContext),
                new InterfaceDefinition<TImplementation, TInterface3>(declarationContext),
                new InterfaceDefinition<TImplementation, TInterface4>(declarationContext),
                new InterfaceDefinition<TImplementation, TInterface5>(declarationContext)
            );
        }
    }
}
