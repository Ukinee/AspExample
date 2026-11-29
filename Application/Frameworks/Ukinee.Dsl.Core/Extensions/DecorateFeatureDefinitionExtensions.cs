using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.DependencyInjection.Core;

namespace Ukinee.Ddd.DependencyInjection.Extensions;

public static class DecorateFeatureDefinitionExtensions
{
    extension(ServiceFeatureDefinition serviceFeature)
    {
        public ServiceDslNode Decorate<TImplementation, TInterface>(DeclarationPlace declPlace, int orderBy)
        where TImplementation : class, TInterface
        where TInterface : class
        {
            var decorator = DecoratorDefinition.Create<TImplementation, TInterface>(declPlace, orderBy);

            serviceFeature.Decorators.Add(decorator);

            return serviceFeature;
        }
    }
}
