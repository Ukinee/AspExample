using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Dsl.Core.Core;
using Ukinee.Dsl.Core.Core.Diagnostics;

namespace Ukinee.Ddd.Client.Synchronization.Dsl.Diagnostics;

public class SynchronizationDeclaredWithoutNotificationSourceDiagnostic(
    DeclarationContext declarationContext,
    IEntityDefinitionNode definitionNode
) : IDiagnostic
{
    public DiagnosticSeverity Severity => DiagnosticSeverity.Warning;
    public INode Source { get; } = definitionNode;
    public string Code => SyncClientDiagnosticsCodes.SynchronizationDeclaredWithoutNotificationSourceDiagnostic;


    public string Format()
    {
        throw new NotImplementedException();
    }
}