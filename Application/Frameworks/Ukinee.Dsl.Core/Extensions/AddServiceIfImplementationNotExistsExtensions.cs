using Microsoft.Extensions.DependencyInjection;
using Ukinee.Dsl.Core.Declarations;
using Ukinee.Dsl.Core.ServiceDefinitions;

namespace Ukinee.Dsl.Core.Extensions;

public static class AddServiceIfImplementationNotExistsExtensions
{
    extension(ServiceFeatureDefinition serviceFeature)
    {
        public ServiceFeatureDefinition AddServiceIfImplementationNotExists<TImplementation>(DeclarationContext declarationContext, ServiceLifetime serviceLifetime)
        where TImplementation : class
        {
            if (serviceFeature.Services.Any(s => s.ImplementationType == typeof(TImplementation)))
                return serviceFeature;

            var definition = ServiceDefinition
                .CreateTypeBased<TImplementation>(declarationContext, serviceLifetime);

            serviceFeature.Services.Add(definition);

            return serviceFeature;
        }

        public ServiceFeatureDefinition AddServiceIfImplementationNotExists<TImplementation, TInterface>(DeclarationContext declarationContext, ServiceLifetime serviceLifetime)
        where TImplementation : class, TInterface
        where TInterface : class
        {
            if (serviceFeature.Services.Any(s => s.ImplementationType == typeof(TImplementation)))
                return serviceFeature;

            var definition = ServiceDefinition
                .Create<TImplementation, TInterface>(declarationContext, serviceLifetime);

            serviceFeature.Services.Add(definition);

            return serviceFeature;
        }

        public ServiceFeatureDefinition AddServiceIfImplementationNotExists<TImplementation, TInterface1, TInterface2>(
            DeclarationContext declarationContext,
            ServiceLifetime serviceLifetime
        )
        where TImplementation : class, TInterface1, TInterface2
        where TInterface1 : class
        where TInterface2 : class
        {
            if (serviceFeature.Services.Any(s => s.ImplementationType == typeof(TImplementation)))
                return serviceFeature;

            var definition = ServiceDefinition
                .Create<TImplementation, TInterface1, TInterface2>(declarationContext, serviceLifetime);

            serviceFeature.Services.Add(definition);

            return serviceFeature;
        }

        public ServiceFeatureDefinition AddServiceIfImplementationNotExists<TImplementation, TInterface1, TInterface2, TInterface3>(
            DeclarationContext declarationContext,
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
                .Create<TImplementation, TInterface1, TInterface2, TInterface3>(declarationContext, serviceLifetime);

            serviceFeature.Services.Add(definition);

            return serviceFeature;
        }

        public ServiceFeatureDefinition AddServiceIfImplementationNotExists<TImplementation, TInterface1, TInterface2, TInterface3, TInterface4>(
            DeclarationContext declarationContext,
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
                .Create<TImplementation, TInterface1, TInterface2, TInterface3, TInterface4>(declarationContext, serviceLifetime);

            serviceFeature.Services.Add(definition);

            return serviceFeature;
        }

        public ServiceFeatureDefinition AddServiceIfImplementationNotExists<TImplementation, TInterface1, TInterface2, TInterface3, TInterface4, TInterface5>(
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
            if (serviceFeature.Services.Any(s => s.ImplementationType == typeof(TImplementation)))
                return serviceFeature;

            var definition = ServiceDefinition
                .Create<TImplementation, TInterface1, TInterface2, TInterface3, TInterface4, TInterface5>(declarationContext, serviceLifetime);

            serviceFeature.Services.Add(definition);

            return serviceFeature;
        }
    }
}
