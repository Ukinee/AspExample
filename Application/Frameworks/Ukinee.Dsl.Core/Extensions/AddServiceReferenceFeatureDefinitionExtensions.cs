using Microsoft.Extensions.DependencyInjection;
using Ukinee.Dsl.Core.Core;

namespace Ukinee.Dsl.Core.Extensions;

public static class AddServiceReferenceFeatureDefinitionExtensions
{
    extension(ServiceFeatureDefinition serviceFeature)
    {
        public ServiceFeatureDefinition AddServiceReference<TSource, TTarget>(DeclarationPlace declarationPlace, ServiceLifetime serviceLifetime)
        where TTarget : class
        where TSource : class, TTarget
        {
            var source = new ReferenceServiceSource<TSource, TTarget>(serviceLifetime);

            var definition = new ServiceDefinition(
                declarationPlace,
                source,
                []
            );

            serviceFeature.Services.Add(definition);

            return serviceFeature;
        }
    }
}
