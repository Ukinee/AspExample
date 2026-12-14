using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Dsl.Core.Core;

namespace Ukinee.Ddd.Client.Synchronization.Dsl.Diagnostics;

public class SynchronizationDeclaredWithoutNotificationSourceDiagnostic(
    DeclarationContext declarationContext,
    IEntityDefinitionNode definitionNode
) : IDiagnostic
{
    public DiagnosticSeverity Severity => DiagnosticSeverity.Warning;
    public INode Source { get; }
    public string Code { get; }


    public string Format()
    {
        throw new NotImplementedException();
    }
}