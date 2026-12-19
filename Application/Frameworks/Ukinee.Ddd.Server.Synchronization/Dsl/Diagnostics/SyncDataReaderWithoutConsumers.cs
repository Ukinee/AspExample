using Ukinee.Ddd.Common.Dsl;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Server.Synchronization.Contracts;
using Ukinee.Dsl.Core;
using Ukinee.Dsl.Core.Declarations;
using Ukinee.Dsl.Core.Diagnostics;

namespace Ukinee.Ddd.Server.Synchronization.Dsl.Diagnostics;

public class SyncDataReaderWithoutConsumers<TTag, TIdentifier, TEntity> : IDiagnostic
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
{
    private readonly IEntityModuleNode _storageModule;

    public SyncDataReaderWithoutConsumers(IEntityModuleNode storageModule)
    {
        _storageModule = storageModule;
    }

    public DiagnosticSeverity Severity => DiagnosticSeverity.Warning;
    public INode Source => _storageModule;
    public string Code => DslConstants.Extensions.Synchronization.Server.Diagnostics.SyncDataReaderWithoutConsumers;

    public string Format()
    {
        var moduleName = DescriberHelper.TypeName(_storageModule.GetType());
        
        return $"{moduleName} is registered as a synchronization source but does not declare consumers. "
               + $"Consumer is service that uses {nameof(ISyncDataReader<,,>)}. For example, {DslConstants.Extensions.Synchronization.Server.AddSynchronizationProviderForLeaves} on ApiServer for client synchronization or {DslConstants.Extensions.Synchronization.Server.AddReplicationSource} for service replication";
    }
}
