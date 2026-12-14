using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Dsl.Core.Core;
using Ukinee.Dsl.Core.Core.Diagnostics;

namespace Ukinee.Ddd.Server.Synchronization.Dsl.Diagnostics;

public class NoClientSyncNotificationSource<TTag, TIdentifier, TEntity> : IDiagnostic
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
{
    public NoClientSyncNotificationSource(IEntityModuleNode storageModule)
    {
        Source = storageModule;
    }

    public DiagnosticSeverity Severity => DiagnosticSeverity.Warning;
    public INode Source { get; }
    public string Code => SyncServerDiagnosticsCodes.NoClientSyncNotificationSource;

    public string Format()
    {
        throw new NotImplementedException();
    }
}
