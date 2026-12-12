using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Dsl.Core.Core;

namespace Ukinee.Ddd.Client.Synchronization.Dsl.Dicagnostics;

public class SynchronizationDeclaredWithoutItsModulesDiagnostic(
    DeclarationContext declarationContext,
    IEntityDefinitionNode definitionNode
) : IDiagnostic
{
    public DiagnosticSeverity Severity => DiagnosticSeverity.Information;
    public INode Source { get; }
    public string Code { get; }

    public string Format(string indentation)
    {
        throw new NotImplementedException();
    }
}