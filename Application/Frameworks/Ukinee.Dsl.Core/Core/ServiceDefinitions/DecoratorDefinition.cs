namespace Ukinee.Dsl.Core.Core.ServiceDefinitions;

public class DecoratorDefinition
{
    public DecoratorDefinition(
        DeclarationContext declarationContext,
        int orderBy,
        Type type,
        Type implementationType
    )
    {
        ThrowHelper.ThrowIfImplementationTypeInNotDerivedFromInterface(declarationContext, implementationType, type);
        ThrowHelper.ThrowIfDecoratorDoesNotContainWrappingConstructorParameter(declarationContext, implementationType, type);
        ThrowHelper.ThrowIfImplementationTypeIsAbstractOrInterface(declarationContext, implementationType);
        ThrowHelper.ThrowIfImplementationTypeIsOpenGeneric(declarationContext, implementationType);

        DeclarationContext = declarationContext;
        OrderBy = orderBy;
        WrappingType = type;
        ImplementationType = implementationType;
    }

    public DeclarationContext DeclarationContext { get; }

    public int OrderBy { get; }

    public Type WrappingType { get; }
    public Type ImplementationType { get; }
}