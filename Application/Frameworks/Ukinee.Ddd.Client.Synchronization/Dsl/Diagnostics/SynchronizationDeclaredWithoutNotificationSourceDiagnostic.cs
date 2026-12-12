using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Dsl.Core.Core;

namespace Ukinee.Ddd.Client.Synchronization.Dsl.Dicagnostics;

public class SynchronizationDeclaredWithoutNotificationSourceDiagnostic(
    DeclarationContext declarationContext,
    IEntityDefinitionNode definitionNode,
    IClientSynchronizationStore store,
    IClientSynchronizationExecutor executor
) : IDiagnostic
{
    public DiagnosticSeverity Severity => DiagnosticSeverity.Warning;
    public INode Source { get; }
    public string Code { get; }


    public string Format(string indentation)
    {
        throw new NotImplementedException();
    }
}