using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Synchronization.Dsl;
using Ukinee.Ddd.Server.Synchronization.Contracts;
using Ukinee.Ddd.Server.Synchronization.Dsl.Diagnostics;
using Ukinee.Dsl.Core;
using Ukinee.Dsl.Core.Declarations;
using Ukinee.Dsl.Core.Visitors;

namespace Ukinee.Ddd.Server.Synchronization.Dsl;

public sealed class SyncServerConsistencyValidator<TTag, TIdentifier, TEntity> : IExtensionNode
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
{
    private readonly IEntityModuleNode _storageModule;
    public DeclarationContext DeclarationContext { get; }
    public VisitorNodeTypes VisitorNodeType => VisitorNodeTypes.Extension;

    public SyncServerConsistencyValidator(IEntityModuleNode storageModule, DeclarationContext context)
    {
        _storageModule = storageModule;
        DeclarationContext = context;
    }

    public void Accept(DslDiagnosticVisitor visitor)
    {
        var hasStorage = HasStorage();

        var consumers = _storageModule.Traverse().OfType<IServerSynchronizationSotConsumer>().ToList();
        var hasClientNotification = _storageModule.Traverse().OfType<IServerClientSyncNotificationSource>().Any();

        if (consumers.Count != 0 && !hasStorage)
            visitor.Report(new SyncConsumerWithoutSyncDataReader<TTag, TIdentifier, TEntity>(_storageModule, consumers));

        if (!hasClientNotification)
            visitor.Report(new NoClientSyncNotificationSource<TTag, TIdentifier, TEntity>(_storageModule));

        if (hasStorage && consumers.Count == 0)
            visitor.Report(new SyncDataReaderWithoutConsumers<TTag, TIdentifier, TEntity>(_storageModule));
    }

    private bool HasStorage()
    {
        var hasStorage = _storageModule
            .Traverse()
            .OfType<IRegistererNode>()
            .SelectMany(r => r.RegisteringTypes)
            .Where(r => r.IsGenericType)
            .Any(t => t.GetGenericTypeDefinition() == typeof(ISyncDataReader<,,>));

        return hasStorage;
    }

    public void Accept(DslDebugViewVisitor visitor)
    {
        var hasStorage = HasStorage();

        var hasConsumers = _storageModule.Traverse().OfType<IServerSynchronizationSotConsumer>().Any();
        var hasClientNotification = _storageModule.Traverse().OfType<IServerClientSyncNotificationSource>().Any();

        visitor.AddHeader(this);

        if (!visitor.VisitorViewOptions.HasFlagFast(VisitorViewOptions.NodeFeatureDescriptions))
            return;

        using (visitor.IndentationScope())
        {
            var indentation = visitor.Indentation;

            visitor.Builder.AppendLine($"{indentation}{nameof(hasStorage)}: {hasStorage}");
            visitor.Builder.AppendLine($"{indentation}{nameof(hasConsumers)}: {hasConsumers}");
            visitor.Builder.Append($"{indentation}{nameof(hasClientNotification)}: {hasClientNotification}");
        }
    }

    public static void TryAdd(IEntityModuleNode moduleNode, DeclarationContext declarationContext)
    {
        if (moduleNode.Extensions.OfType<SyncServerConsistencyValidator<TTag, TIdentifier, TEntity>>().Any())
            return;

        var validator = new SyncServerConsistencyValidator<TTag, TIdentifier, TEntity>(moduleNode, declarationContext);

        moduleNode.Extensions.Add(validator);
    }
}
