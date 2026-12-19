using Ukinee.Dsl.Core.Declarations;

namespace Ukinee.Dsl.Core.ServiceDefinitions;

internal class ThrowHelper
{
    public static void ThrowIfImplementationTypeInNotDerivedFromInterface(DeclarationContext declarationContext, Type implementationType, Type interfaceType)
    {
        if (!implementationType.IsAssignableTo(interfaceType))
            throw new InternalDslException(declarationContext, $"{implementationType} does not implement {interfaceType.Name}");
    }

    public static void ThrowIfImplementationTypeIsAbstractOrInterface(DeclarationContext declarationContext, Type implementationType)
    {
        if (implementationType.IsAbstract || implementationType.IsInterface)
            throw new InternalDslException(declarationContext, $"{implementationType} cannot be abstract/interface");
    }

    public static void ThrowIfImplementationTypeIsOpenGeneric(DeclarationContext declarationContext, Type implementationType)
    {
        if (implementationType.IsGenericTypeDefinition)
            throw new InternalDslException(declarationContext, $"{implementationType} cannot be open generic");
    }

    public static void ThrowIfDecoratorDoesNotContainWrappingConstructorParameter(DeclarationContext declarationContext, Type implementationType, Type wrappingType)
    {
        var hasValidCtor = implementationType
            .GetConstructors()
            .Any(c => c
                .GetParameters()
                .Count(p => p.ParameterType.IsAssignableFrom(wrappingType)) == 1
            );

        if (!hasValidCtor)
            throw new InternalDslException(declarationContext, $"{implementationType} must have a single constructor with one wrapping parameter {wrappingType}");
    }
}