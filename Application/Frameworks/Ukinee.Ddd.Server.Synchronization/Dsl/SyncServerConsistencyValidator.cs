using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Synchronization.Dsl;
using Ukinee.Ddd.Server.Synchronization.Contracts;
using Ukinee.Dsl.Core.Core;

namespace Ukinee.Ddd.Server.Synchronization.Dsl;

public static class SyncServerConsistencyValidatorHelper
{
    public static void AddIfNotExists<TTag, TIdentifier, TEntity>(IEntityModuleNode moduleNode, DeclarationContext declarationContext)
    where TEntity : class, IEntity<TIdentifier>
    where TIdentifier : struct, IEquatable<TIdentifier>
    {
        if (moduleNode.Extensions.OfType<SyncServerConsistencyValidator<TTag, TIdentifier, TEntity>>().Any())
            return;

        var validator = new SyncServerConsistencyValidator<TTag, TIdentifier, TEntity>(moduleNode, declarationContext);

        moduleNode.Extensions.Add(validator);
    }
}

public sealed class SyncServerConsistencyValidator<TTag, TIdentifier, TEntity> : IExtensionNode
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
{
    private readonly IEntityModuleNode _storageModule;
    public DeclarationContext DeclarationContext { get; }
    public NodeTypes NodeType => NodeTypes.Extension;

    public SyncServerConsistencyValidator(IEntityModuleNode storageModule, DeclarationContext context)
    {
        _storageModule = storageModule;
        DeclarationContext = context;
    }

    public void Accept(DslDiagnosticVisitor visitor)
    {
        var hasStorage = HasStorage();
        
        var hasConsumers = _storageModule.Traverse().OfType<IServerSynchronizationSotConsumer>().Any();
        var hasClientNotification = _storageModule.Traverse().OfType<IServerClientSyncNotificationSource>().Any();

        if (hasConsumers && !hasStorage)
            visitor.Report(new SyncConsumerWithoutSourceOfTruthDiagnostic<TTag, TIdentifier, TEntity>(_storageModule));

        if (!hasClientNotification)
            visitor.Report(new NoClientSyncNotificationSource<TTag, TIdentifier, TEntity>(_storageModule));

        if (hasStorage && !hasConsumers)
            visitor.Report(new SourceOfTruthWithoutConsumersDiagnostic<TTag, TIdentifier, TEntity>(_storageModule));
    }

    private bool HasStorage()
    {
        var hasStorage = _storageModule
            .Traverse()
            .OfType<IRegistererNode>()
            .SelectMany(r => r.RegisteringInterfaces)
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
}

public class SourceOfTruthWithoutConsumersDiagnostic<TTag, TIdentifier, TEntity> : IDiagnostic
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
{
    public SourceOfTruthWithoutConsumersDiagnostic(IEntityModuleNode storageModule)
    {
        Source = storageModule;
    }

    public DiagnosticSeverity Severity => DiagnosticSeverity.Warning;
    public INode Source { get; }
    public string Code { get; }

    public string Format()
    {
        throw new NotImplementedException();
    }
}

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
    public string Code { get; }

    public string Format()
    {
        throw new NotImplementedException();
    }
}

public class SyncConsumerWithoutSourceOfTruthDiagnostic<TTag, TIdentifier, TEntity> : IDiagnostic
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
{
    public SyncConsumerWithoutSourceOfTruthDiagnostic(IEntityModuleNode storageModule)
    {
        Source = storageModule;
    }

    public DiagnosticSeverity Severity => DiagnosticSeverity.Error;
    public INode Source { get; }
    public string Code { get; }

    public string Format()
    {
        throw new NotImplementedException();
    }
}
