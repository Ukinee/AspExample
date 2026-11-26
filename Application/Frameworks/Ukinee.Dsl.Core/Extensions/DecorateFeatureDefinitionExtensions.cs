using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.DependencyInjection.Core;

namespace Ukinee.Ddd.DependencyInjection.Extensions;

public static class DecorateFeatureDefinitionExtensions
{
    extension(FeatureDefinition feature)
    {
        public FeatureDefinition Decorate<TImplementation, TInterface>(DeclarationPlace declPlace, int orderBy)
        where TImplementation : class, TInterface
        where TInterface : class
        {
            var decorator = DecoratorDefinition.Create<TImplementation, TInterface>(declPlace, orderBy);

            feature.Decorators.Add(decorator);

            return feature;
        }
    }
}
