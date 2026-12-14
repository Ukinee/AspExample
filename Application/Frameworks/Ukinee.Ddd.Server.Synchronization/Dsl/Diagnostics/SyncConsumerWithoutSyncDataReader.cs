using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Dsl.Core.Core;
using Ukinee.Dsl.Core.Core.Diagnostics;

namespace Ukinee.Ddd.Server.Synchronization.Dsl.Diagnostics;

public class SyncConsumerWithoutSyncDataReader<TTag, TIdentifier, TEntity> : IDiagnostic
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
{
    public SyncConsumerWithoutSyncDataReader(IEntityModuleNode storageModule)
    {
        Source = storageModule;
    }

    public DiagnosticSeverity Severity => DiagnosticSeverity.Error;
    public INode Source { get; }
    public string Code => SyncServerDiagnosticsCodes.SyncConsumerWithoutSyncDataReader;


    public string Format()
    {
        throw new NotImplementedException();
    }
}