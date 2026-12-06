using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.DependencyInjection.Core;

namespace Ukinee.Ddd.DependencyInjection.Extensions;

public static class AddServiceIfImplementationNotExistsExtensions
{
    extension(ServiceFeatureDefinition serviceFeature)
    {
        public ServiceFeatureDefinition AddServiceIfImplementationNotExists<TImplementation>(DeclarationPlace declarationPlace, ServiceLifetime serviceLifetime)
        where TImplementation : class
        {
            if (serviceFeature.Services.Any(s => s.ImplementationType == typeof(TImplementation)))
                return serviceFeature;

            var definition = ServiceDefinition
                .CreateTypeBased<TImplementation>(declarationPlace, serviceLifetime);

            serviceFeature.Services.Add(definition);

            return serviceFeature;
        }

        public ServiceFeatureDefinition AddServiceIfImplementationNotExists<TImplementation, TInterface>(DeclarationPlace declarationPlace, ServiceLifetime serviceLifetime)
        where TImplementation : class, TInterface
        where TInterface : class
        {
            if (serviceFeature.Services.Any(s => s.ImplementationType == typeof(TImplementation)))
                return serviceFeature;

            var definition = ServiceDefinition
                .Create<TImplementation, TInterface>(declarationPlace, serviceLifetime);

            serviceFeature.Services.Add(definition);

            return serviceFeature;
        }

        public ServiceFeatureDefinition AddServiceIfImplementationNotExists<TImplementation, TInterface1, TInterface2>(
            DeclarationPlace declarationPlace,
            ServiceLifetime serviceLifetime
        )
        where TImplementation : class, TInterface1, TInterface2
        where TInterface1 : class
        where TInterface2 : class
        {
            if (serviceFeature.Services.Any(s => s.ImplementationType == typeof(TImplementation)))
                return serviceFeature;

            var definition = ServiceDefinition
                .Create<TImplementation, TInterface1, TInterface2>(declarationPlace, serviceLifetime);

            serviceFeature.Services.Add(definition);

            return serviceFeature;
        }

        public ServiceFeatureDefinition AddServiceIfImplementationNotExists<TImplementation, TInterface1, TInterface2, TInterface3>(
            DeclarationPlace declarationPlace,
            ServiceLifetime serviceLifetime
        )
        where TImplementation : class, TInterface1, TInterface2, TInterface3
        where TInterface1 : class
        where TInterface2 : class
        where TInterface3 : class
        {
            if (serviceFeature.Services.Any(s => s.ImplementationType == typeof(TImplementation)))
                return serviceFeature;

            var definition = ServiceDefinition
                .Create<TImplementation, TInterface1, TInterface2, TInterface3>(declarationPlace, serviceLifetime);

            serviceFeature.Services.Add(definition);

            return serviceFeature;
        }

        public ServiceFeatureDefinition AddServiceIfImplementationNotExists<TImplementation, TInterface1, TInterface2, TInterface3, TInterface4>(
            DeclarationPlace declarationPlace,
            ServiceLifetime serviceLifetime
        )
        where TImplementation : class, TInterface1, TInterface2, TInterface3, TInterface4
        where TInterface1 : class
        where TInterface2 : class
        where TInterface3 : class
        where TInterface4 : class
        {
            if (serviceFeature.Services.Any(s => s.ImplementationType == typeof(TImplementation)))
                return serviceFeature;

            var definition = ServiceDefinition
                .Create<TImplementation, TInterface1, TInterface2, TInterface3, TInterface4>(declarationPlace, serviceLifetime);

            serviceFeature.Services.Add(definition);

            return serviceFeature;
        }

        public ServiceFeatureDefinition AddServiceIfImplementationNotExists<TImplementation, TInterface1, TInterface2, TInterface3, TInterface4, TInterface5>(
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
            if (serviceFeature.Services.Any(s => s.ImplementationType == typeof(TImplementation)))
                return serviceFeature;

            var definition = ServiceDefinition
                .Create<TImplementation, TInterface1, TInterface2, TInterface3, TInterface4, TInterface5>(declarationPlace, serviceLifetime);

            serviceFeature.Services.Add(definition);

            return serviceFeature;
        }
    }
}
