using Ukinee.Ddd.Client.Synchronization.Contracts;
using Ukinee.Ddd.Common.Dsl;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Dsl.Core;
using Ukinee.Dsl.Core.Declarations;
using Ukinee.Dsl.Core.Diagnostics;

namespace Ukinee.Ddd.Client.Synchronization.Dsl.Diagnostics;

public class SynchronizationDeclaredWithoutSyncTargetDiagnostic(
    DeclarationContext declarationContext,
    IEntityDefinitionNode definitionNode
) : IDiagnostic
{
    public DiagnosticSeverity Severity => DiagnosticSeverity.Error;
    public INode Source { get; } = definitionNode;
    public string Code => SyncClientDiagnosticsCodes.SynchronizationDeclaredWithoutSyncTargetDiagnostic;

    public string Format()
    {
        return $"{nameof(ISyncTarget<,,>)} is not registered for this synchronization leaf. "
               + $"{nameof(ISyncTarget<,,>)} is where the data pushed from the server is applied; without it the client cannot store the synchronized state. "
               + $"Register it by calling .Ddd.{DddHints.Replication.RegisterAsSynchronizationLeaf}(...) inside a storage context "
               + $"(.{DddHints.Storage.InMemoryStoreContext}, .{DddHints.Storage.SoftDeletionDatabaseStorageContext}, or .{DddHints.Storage.HardDeletionDatabaseStorageContext}).";
    }
}
 