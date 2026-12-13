using System.Text;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Synchronization.Dsl;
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
        var hasSot = _storageModule.Traverse().OfType<IServerAsSynchronizationSot>().Any();
        var hasConsumers = _storageModule.Traverse().OfType<IServerSynchronizationSotConsumer>().Any();
        var hasClientNotification = _storageModule.Traverse().OfType<IServerClientSyncNotificationSource>().Any();

        if (hasConsumers && !hasSot)
            visitor.Report(new SyncConsumerWithoutSourceOfTruthDiagnostic<TTag, TIdentifier, TEntity>(_storageModule));

        if (!hasClientNotification)
            visitor.Report(new NoClientSyncNotificationSource<TTag, TIdentifier, TEntity>(_storageModule));

        if (hasSot && !hasConsumers)
            visitor.Report(new SourceOfTruthWithoutConsumersDiagnostic<TTag, TIdentifier, TEntity>(_storageModule));
    }

    public void Accept(DslDebugViewVisitor visitor)
    {
        var hasSot = _storageModule.Traverse().OfType<IServerAsSynchronizationSot>().Any();
        var hasConsumers = _storageModule.Traverse().OfType<IServerSynchronizationSotConsumer>().Any();
        var hasClientNotification = _storageModule.Traverse().OfType<IServerClientSyncNotificationSource>().Any();

        visitor.AddHeader(this);

        using (visitor.IndentationScope())
        {
            var indentation = visitor.Indentation;

            visitor.Builder.AppendLine($"{indentation}{nameof(hasSot)}: {hasSot}");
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

    public DiagnosticSeverity Severity { get; }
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

    public DiagnosticSeverity Severity { get; }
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

    public DiagnosticSeverity Severity { get; }
    public INode Source { get; }
    public string Code { get; }

    public string Format()
    {
        throw new NotImplementedException();
    }
}
