using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.DependencyInjection.Core;

namespace Ukinee.Ddd.DependencyInjection.Extensions;

public static class AddServiceFeatureDefinitionExtensions
{
    extension(ServiceFeatureDefinition serviceFeature)
    {
        public ServiceFeatureDefinition AddService<TImplementation>(DeclarationPlace declarationPlace, ServiceLifetime serviceLifetime)
        where TImplementation : class
        {
            var definition = ServiceDefinition
                .CreateTypeBased<TImplementation>(declarationPlace, serviceLifetime);

            serviceFeature.Services.Add(definition);

            return serviceFeature;
        }
        
        public ServiceFeatureDefinition AddService<TImplementation, TInterface>(DeclarationPlace declarationPlace, ServiceLifetime serviceLifetime)
        where TImplementation : class, TInterface
        where TInterface : class
        {
            var definition = ServiceDefinition
                .Create<TImplementation, TInterface>(declarationPlace, serviceLifetime);

            serviceFeature.Services.Add(definition);

            return serviceFeature;
        }

        public ServiceFeatureDefinition AddService<TImplementation, TInterface1, TInterface2>(DeclarationPlace declarationPlace, ServiceLifetime serviceLifetime)
        where TImplementation : class, TInterface1, TInterface2
        where TInterface1 : class
        where TInterface2 : class
        {
            var definition = ServiceDefinition
                .Create<TImplementation, TInterface1, TInterface2>(declarationPlace, serviceLifetime);

            serviceFeature.Services.Add(definition);

            return serviceFeature;
        }

        public ServiceFeatureDefinition AddService<TImplementation, TInterface1, TInterface2, TInterface3>(DeclarationPlace declarationPlace, ServiceLifetime serviceLifetime)
        where TImplementation : class, TInterface1, TInterface2, TInterface3
        where TInterface1 : class
        where TInterface2 : class
        where TInterface3 : class
        {
            var definition = ServiceDefinition
                .Create<TImplementation, TInterface1, TInterface2, TInterface3>(declarationPlace, serviceLifetime);

            serviceFeature.Services.Add(definition);

            return serviceFeature;
        }
        
        public ServiceFeatureDefinition AddService<TImplementation, TInterface1, TInterface2, TInterface3, TInterface4>(DeclarationPlace declarationPlace, ServiceLifetime serviceLifetime)
        where TImplementation : class, TInterface1, TInterface2, TInterface3, TInterface4
        where TInterface1 : class
        where TInterface2 : class
        where TInterface3 : class
        where TInterface4 : class
        {
            var definition = ServiceDefinition
                .Create<TImplementation, TInterface1, TInterface2, TInterface3, TInterface4>(declarationPlace, serviceLifetime);

            serviceFeature.Services.Add(definition);

            return serviceFeature;
        }
        
        public ServiceFeatureDefinition AddService<TImplementation, TInterface1, TInterface2, TInterface3, TInterface4, TInterface5>(DeclarationPlace declarationPlace, ServiceLifetime serviceLifetime)
        where TImplementation : class, TInterface1, TInterface2, TInterface3, TInterface4, TInterface5
        where TInterface1 : class
        where TInterface2 : class
        where TInterface3 : class
        where TInterface4 : class
        where TInterface5 : class
        {
            var definition = ServiceDefinition
                .Create<TImplementation, TInterface1, TInterface2, TInterface3, TInterface4, TInterface5>(declarationPlace, serviceLifetime);

            serviceFeature.Services.Add(definition);

            return serviceFeature;
        }
    }
}
