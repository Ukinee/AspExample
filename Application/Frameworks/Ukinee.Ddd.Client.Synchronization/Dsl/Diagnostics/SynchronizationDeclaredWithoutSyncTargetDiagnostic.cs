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
    public string Code => DslConstants.Extensions.Synchronization.Client.Diagnostics.SynchronizationDeclaredWithoutSyncTargetDiagnostic;

    public string Format()
    {
        return $"{nameof(ISyncTarget<,,>)} is not registered for this synchronization leaf. "
               + $"{nameof(ISyncTarget<,,>)} is where the data pushed from the server is applied; without it the client cannot store the synchronized state. "
               + $"Register it by calling .Ddd.{DslConstants.Extensions.Synchronization.Client.RegisterAsSynchronizationLeaf}(...) inside a storage context "
               + $"(.{DslConstants.Core.Storage.InMemoryStoreContext}, .{DslConstants.Core.Storage.SoftDeletionDatabaseStorageContext}, or .{DslConstants.Core.Storage.HardDeletionDatabaseStorageContext}).";
    }
}
 