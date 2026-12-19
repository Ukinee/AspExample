using Ukinee.Dsl.Core.Declarations;

namespace Ukinee.Dsl.Core;

public class InternalDslException : InvalidOperationException
{
    public InternalDslException(DeclarationContext declarationContext, string message)  : base($"[{declarationContext}] {message}")
    {
        DeclarationContext = declarationContext;
    }

    public DeclarationContext DeclarationContext { get; }
}


public class DslException : InvalidOperationException
{
    public DslException(DeclarationContext declarationContext, string message)  : base($"[{declarationContext}] {message}")
    {
        DeclarationContext = declarationContext;
    }

    public DeclarationContext DeclarationContext { get; }
}
