using Ukinee.Ddd.DependencyInjection.Core;

namespace Ukinee.Ddd.DependencyInjection.Extensions;

public static class CreateDecoratorDefinitionExtensions
{
    extension(DecoratorDefinition)
    {
        public static DecoratorDefinition Create<TImplementation, TInterface>(DeclarationPlace declPlace, int orderBy)
        where TImplementation : class, TInterface
        where TInterface : class
        {
            return new DecoratorDefinition(declPlace, orderBy, typeof(TInterface), typeof(TImplementation));
        }
    }
}
