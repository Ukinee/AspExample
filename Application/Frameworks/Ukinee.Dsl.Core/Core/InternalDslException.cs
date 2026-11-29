namespace Ukinee.Ddd.DependencyInjection.Core;

public class InternalDslException : InvalidOperationException
{
    public InternalDslException(DeclarationPlace declarationPlace, string message)  : base($"[{declarationPlace}] {message}")
    {
        DeclarationPlace = declarationPlace;
    }

    public DeclarationPlace DeclarationPlace { get; }
}


public class DslException : InvalidOperationException
{
    public DslException(DeclarationPlace declarationPlace, string message)  : base($"[{declarationPlace}] {message}")
    {
        DeclarationPlace = declarationPlace;
    }

    public DeclarationPlace DeclarationPlace { get; }
}
