using Ukinee.Ddd.DependencyInjection.Core;

namespace Ukinee.Ddd.DependencyInjection.Extensions;

public static class AddServiceInstanceFeatureDefinitionExtensions
{
    extension(ServiceFeatureDefinition serviceFeature)
    {
        public ServiceFeatureDefinition AddService<TImplementation>(
            TImplementation instance,
            DeclarationPlace declarationPlace,
            params List<IInterfaceDefinition> interfaces
        )
        where TImplementation : class
        {
            var source = new InstanceServiceSource<TImplementation>(instance);

            var definition = new ServiceDefinition(declarationPlace, source, interfaces);

            serviceFeature.Services.Add(definition);

            return serviceFeature;
        }

        public ServiceFeatureDefinition AddService<TImplementation, TInterface>(TImplementation instance, DeclarationPlace declarationPlace)
        where TImplementation : class, TInterface
        where TInterface : class
        {
            return serviceFeature.AddService(
                instance,
                declarationPlace,
                new InterfaceDefinition<TImplementation, TInterface>(declarationPlace)
            );
        }

        public ServiceFeatureDefinition AddService<TImplementation, TInterface1, TInterface2>(TImplementation instance, DeclarationPlace declarationPlace)
        where TImplementation : class, TInterface1, TInterface2
        where TInterface1 : class
        where TInterface2 : class
        {
            return serviceFeature.AddService(
                instance,
                declarationPlace,
                new InterfaceDefinition<TImplementation, TInterface1>(declarationPlace),
                new InterfaceDefinition<TImplementation, TInterface2>(declarationPlace)
            );
        }

        public ServiceFeatureDefinition AddService<TImplementation, TInterface1, TInterface2, TInterface3>(TImplementation instance, DeclarationPlace declarationPlace)
        where TImplementation : class, TInterface1, TInterface2, TInterface3
        where TInterface1 : class
        where TInterface2 : class
        where TInterface3 : class
        {
            return serviceFeature.AddService(
                instance,
                declarationPlace,
                new InterfaceDefinition<TImplementation, TInterface1>(declarationPlace),
                new InterfaceDefinition<TImplementation, TInterface2>(declarationPlace),
                new InterfaceDefinition<TImplementation, TInterface3>(declarationPlace)
            );
        }

        public ServiceFeatureDefinition AddService<TImplementation, TInterface1, TInterface2, TInterface3, TInterface4>(TImplementation instance, DeclarationPlace declarationPlace)
        where TImplementation : class, TInterface1, TInterface2, TInterface3, TInterface4
        where TInterface1 : class
        where TInterface2 : class
        where TInterface3 : class
        where TInterface4 : class
        {
            return serviceFeature.AddService(
                instance,
                declarationPlace,
                new InterfaceDefinition<TImplementation, TInterface1>(declarationPlace),
                new InterfaceDefinition<TImplementation, TInterface2>(declarationPlace),
                new InterfaceDefinition<TImplementation, TInterface3>(declarationPlace),
                new InterfaceDefinition<TImplementation, TInterface4>(declarationPlace)
            );
        }

        public ServiceFeatureDefinition AddService<TImplementation, TInterface1, TInterface2, TInterface3, TInterface4, TInterface5>(
            TImplementation instance,
            DeclarationPlace declarationPlace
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
                declarationPlace,
                new InterfaceDefinition<TImplementation, TInterface1>(declarationPlace),
                new InterfaceDefinition<TImplementation, TInterface2>(declarationPlace),
                new InterfaceDefinition<TImplementation, TInterface3>(declarationPlace),
                new InterfaceDefinition<TImplementation, TInterface4>(declarationPlace),
                new InterfaceDefinition<TImplementation, TInterface5>(declarationPlace)
            );
        }
    }
}
