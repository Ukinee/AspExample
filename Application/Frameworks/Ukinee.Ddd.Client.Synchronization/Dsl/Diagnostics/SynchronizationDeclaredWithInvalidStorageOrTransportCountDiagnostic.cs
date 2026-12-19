using Ukinee.Ddd.Common.Dsl;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Dsl.Core;
using Ukinee.Dsl.Core.Declarations;
using Ukinee.Dsl.Core.Diagnostics;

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
    public string Code => DslConstants.Extensions.Synchronization.Client.Diagnostics.SynchronizationDeclaredWithInvalidStorageOrTransportCountDiagnostic;

    public string Format()
    {
        return $"A synchronization leaf requires exactly 1 storage module and 1 transport module, but found {_storage.Count} storage and {_transport.Count} transport. "
               + $"Storage is registered via .{DslConstants.Core.Storage.InMemoryStoreContext} / .{DslConstants.Core.Storage.SoftDeletionDatabaseStorageContext} / .{DslConstants.Core.Storage.HardDeletionDatabaseStorageContext} with .Ddd.{DslConstants.Extensions.Synchronization.Client.RegisterAsSynchronizationLeaf}(...), "
               + $"transport via .{DslConstants.Core.Transport.ApiTransportContext}(...).";
    }
}
