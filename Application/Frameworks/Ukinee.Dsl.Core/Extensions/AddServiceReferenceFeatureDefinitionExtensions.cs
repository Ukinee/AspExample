using Microsoft.Extensions.DependencyInjection;
using Ukinee.Dsl.Core.Declarations;
using Ukinee.Dsl.Core.ServiceDefinitions;

namespace Ukinee.Dsl.Core.Extensions;

public static class AddServiceReferenceFeatureDefinitionExtensions
{
    extension(ServiceFeatureDefinition serviceFeature)
    {
        public ServiceFeatureDefinition AddServiceReference<TSource, TTarget>(DeclarationContext declarationContext, ServiceLifetime serviceLifetime)
        where TTarget : class
        where TSource : class, TTarget
        {
            var source = new ReferenceServiceSource<TSource, TTarget>(serviceLifetime);

            var definition = new ServiceDefinition(
                declarationContext,
                source,
                []
            );

            serviceFeature.Services.Add(definition);

            return serviceFeature;
        }
    }
}
