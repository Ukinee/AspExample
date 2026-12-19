using Ukinee.Ddd.Client.Synchronization.Contracts;
using Ukinee.Ddd.Common.Dsl;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Dsl.Core;
using Ukinee.Dsl.Core.Declarations;
using Ukinee.Dsl.Core.Diagnostics;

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
        return "No client notification source is registered for this synchronization leaf. "
               + $"Without it the client will not learn about new data until it calls {nameof(ICatchUpService<,>)}. "
               + $"Register a push source via {DddHints.Replication.RegisterSynchronizationNotificationSource} (for example, on {DddHints.SignalR.SignalRNotificationClient}), "
               + $"or register your own polling source and add {nameof(ClientSynchronizationNotificationSource)} to a node tree.";
    }
}
