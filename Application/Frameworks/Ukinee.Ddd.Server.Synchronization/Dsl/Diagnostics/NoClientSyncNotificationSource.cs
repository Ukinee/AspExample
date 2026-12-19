using Ukinee.Ddd.Common.Dsl;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Dsl.Core;
using Ukinee.Dsl.Core.Declarations;
using Ukinee.Dsl.Core.Diagnostics;

namespace Ukinee.Ddd.Server.Synchronization.Dsl.Diagnostics;

public class NoClientSyncNotificationSource<TTag, TIdentifier, TEntity> : IDiagnostic
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
{
    private readonly IEntityModuleNode _storageModule;

    public NoClientSyncNotificationSource(IEntityModuleNode storageModule)
    {
        _storageModule = storageModule;
    }

    public DiagnosticSeverity Severity => DiagnosticSeverity.Warning;
    public INode Source => _storageModule;
    public string Code => DslConstants.Extensions.Synchronization.Server.Diagnostics.NoClientSyncNotificationSource;

    public string Format()
    {
        var moduleName = DescriberHelper.TypeName(_storageModule.GetType());

        return $"{moduleName} is registered as a synchronization source but does not declare a client notification source. "
               + $"Unless the client uses short polling, it has no way to be notified about new data. "
               + $"For example, you can use {DslConstants.Extensions.Synchronization.Server.WithImmediateVersionedSink} in {DslConstants.Core.Storage.SignalR.SignalRNotificationServer}.";
    }
}
