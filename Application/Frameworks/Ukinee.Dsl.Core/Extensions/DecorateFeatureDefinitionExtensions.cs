using Ukinee.Dsl.Core.Declarations;
using Ukinee.Dsl.Core.ServiceDefinitions;

namespace Ukinee.Dsl.Core.Extensions;

public static class DecorateFeatureDefinitionExtensions
{
    extension(ServiceFeatureDefinition serviceFeature)
    {
        public ServiceFeatureDefinition Decorate<TImplementation, TInterface>(DeclarationContext declContext, int orderBy)
        where TImplementation : class, TInterface
        where TInterface : class
        {
            var decorator = DecoratorDefinition.Create<TImplementation, TInterface>(declContext, orderBy);

            serviceFeature.Decorators.Add(decorator);

            return serviceFeature;
        }
    }
}
