using Ukinee.Dsl.Core.Core;
using Ukinee.Dsl.Core.Core.ServiceDefinitions;

namespace Ukinee.Dsl.Core.Extensions;

public static class CreateDecoratorDefinitionExtensions
{
    extension(DecoratorDefinition)
    {
        public static DecoratorDefinition Create<TImplementation, TInterface>(DeclarationContext declContext, int orderBy)
        where TImplementation : class, TInterface
        where TInterface : class
        {
            return new DecoratorDefinition(declContext, orderBy, typeof(TInterface), typeof(TImplementation));
        }
    }
}
