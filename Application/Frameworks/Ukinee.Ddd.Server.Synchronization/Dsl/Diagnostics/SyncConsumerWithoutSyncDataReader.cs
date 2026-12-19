using Ukinee.Ddd.Common.Dsl;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Synchronization.Dsl;
using Ukinee.Ddd.Server.Synchronization.Contracts;
using Ukinee.Dsl.Core;
using Ukinee.Dsl.Core.Declarations;
using Ukinee.Dsl.Core.Diagnostics;

namespace Ukinee.Ddd.Server.Synchronization.Dsl.Diagnostics;

public class SyncConsumerWithoutSyncDataReader<TTag, TIdentifier, TEntity> : IDiagnostic
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
{
    private readonly IEntityModuleNode _storageModule;
    private readonly List<IServerSynchronizationSotConsumer> _consumers;

    public SyncConsumerWithoutSyncDataReader(IEntityModuleNode storageModule, List<IServerSynchronizationSotConsumer> consumers)
    {
        _storageModule = storageModule;
        _consumers = consumers;
    }

    public DiagnosticSeverity Severity => DiagnosticSeverity.Error;
    public INode Source => _storageModule;
    public string Code => DslConstants.Extensions.Synchronization.Server.Diagnostics.SyncConsumerWithoutSyncDataReader;

    public string Format()
    {
        var contexts = DescriberHelper.DeclarationsToString(
            _consumers.Select(e => e.Consumer.DeclarationContext).ToList(),
            Environment.NewLine,
            DescriberHelper.Indentation
        );

        var moduleName = DescriberHelper.TypeName(_storageModule.GetType());

        return $"There are several consumers requiting {nameof(ISyncDataReader<,,>)} registered somewhere in {moduleName}. "
               + $"Currently InMemory implementations is not supported as synchronization source. "
               + $"Make sure you configured your database ddd with {DslConstants.Extensions.Synchronization.Server.AsSynchronizationSourceOfTruth}."
               + $"{Environment.NewLine}Consumers declared at:{Environment.NewLine}{contexts}";
    }
}
