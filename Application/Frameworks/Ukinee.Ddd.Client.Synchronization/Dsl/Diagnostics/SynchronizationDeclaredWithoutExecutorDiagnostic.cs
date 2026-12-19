using Ukinee.Ddd.Client.Synchronization.Contracts;
using Ukinee.Ddd.Client.Synchronization.Implementations;
using Ukinee.Ddd.Common.Dsl;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Dsl.Core;
using Ukinee.Dsl.Core.Declarations;
using Ukinee.Dsl.Core.Diagnostics;

namespace Ukinee.Ddd.Client.Synchronization.Dsl.Diagnostics;

public class SynchronizationDeclaredWithoutExecutorDiagnostic(
    DeclarationContext declarationContext,
    IEntityDefinitionNode definitionNode
) : IDiagnostic
{
    public DiagnosticSeverity Severity => DiagnosticSeverity.Error;
    public INode Source { get; } = definitionNode;
    public string Code => SyncClientDiagnosticsCodes.SynchronizationDeclaredWithoutExecutorDiagnostic;

    public string Format()
    {
        return $"The synchronization executor is not registered for this leaf: both {nameof(ICatchUpService<,>)} and {nameof(IEntityResyncService<,,>)} are required. "
               + $"Register them by calling .{DddHints.Replication.AddLeafSynchronizationExecutor}() on the transport's DDD registration.";
    }
}
