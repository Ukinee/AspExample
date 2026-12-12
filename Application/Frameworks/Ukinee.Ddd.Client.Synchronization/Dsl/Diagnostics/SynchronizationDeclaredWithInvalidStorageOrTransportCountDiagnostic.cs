using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Dsl.Core.Core;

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
    public string Code { get; }

    public string Format(string indentation)
    {
        throw new NotImplementedException();
    }
}
