using Ukinee.Ddd.Client.Synchronization.Dsl.Diagnostics;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Dsl.Core.Core;
using Ukinee.Dsl.Core.Core.Diagnostics;

namespace Ukinee.Ddd.Client.Synchronization.Dsl.Dicagnostics;

public class SynchronizationDeclaredWithoutItsModulesDiagnostic(
    DeclarationContext declarationContext,
    IEntityDefinitionNode definitionNode
) : IDiagnostic
{
    public DiagnosticSeverity Severity => DiagnosticSeverity.Information;
    public INode Source { get; } = definitionNode;
    public string Code => SyncClientDiagnosticsCodes.SynchronizationDeclaredWithoutItsModulesDiagnostic;

    public string Format()
    {
        throw new NotImplementedException();
    }
}