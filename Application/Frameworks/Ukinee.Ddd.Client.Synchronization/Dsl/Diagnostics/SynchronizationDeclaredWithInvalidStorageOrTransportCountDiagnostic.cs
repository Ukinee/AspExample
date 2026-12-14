using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Dsl.Core.Core;
using Ukinee.Dsl.Core.Core.Diagnostics;

namespace Ukinee.Ddd.Client.Synchronization.Dsl.Diagnostics;

public class SynchronizationDeclaredWithInvalidStorageOrTransportCountDiagnostic : IDiagnostic
{
    private readonly List<IStorageModuleNode> _storage;
    private readonly List<ITransportModuleNode> _transport;

    public SynchronizationDeclaredWithInvalidStorageOrTransportCountDiagnostic(
        IEntityDefinitionNode definitionNode,
        List<IStorageModuleNode> storage,
        List<ITransportModuleNode> transport
    )
    {
        _storage = storage;
        _transport = transport;
        Source = definitionNode;
    }

    public DiagnosticSeverity Severity => DiagnosticSeverity.Error;
    public INode Source { get; }
    public string Code => SyncClientDiagnosticsCodes.SynchronizationDeclaredWithInvalidStorageOrTransportCountDiagnostic;

    public string Format()
    {
        throw new NotImplementedException();
    }
}
