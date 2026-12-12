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

    public SyncServerConsistencyValidator(IEntityModuleNode storageModule, DeclarationContext context)
    {
        _storageModule = storageModule;
        DeclarationContext = context;
    }

    public string ToStructuredString(TraversalContext context)
    {
        var hasSot = _storageModule.Traverse().OfType<IServerAsSynchronizationSot>().Any();
        var hasConsumers = _storageModule.Traverse().OfType<IServerSynchronizationSotConsumer>().Any();
        var hasClientNotification = _storageModule.Traverse().OfType<IServerClientSyncNotificationSource>().Any();

        using (context.ContextScope(DeclarationContext))
        {
            var builder = new StringBuilder();

            context.AddHeader(this, builder);

            using (context.IndentationScope())
            {
                var indentation = context.Indentation;

                builder.AppendLine($"{indentation}{nameof(hasSot)}: {hasSot}");
                builder.AppendLine($"{indentation}{nameof(hasConsumers)}: {hasConsumers}");
                builder.Append($"{indentation}{nameof(hasClientNotification)}: {hasClientNotification}");

                if (hasConsumers && !hasSot)
                    context.Report(new SyncConsumerWithoutSourceOfTruthDiagnostic<TTag, TIdentifier, TEntity>(_storageModule));

                if (!hasClientNotification)
                    context.Report(new NoClientSyncNotificationSource<TTag, TIdentifier, TEntity>(_storageModule));

                if (hasSot && !hasConsumers)
                    context.Report(new SourceOfTruthWithoutConsumersDiagnostic<TTag, TIdentifier, TEntity>(_storageModule));

                return builder.ToString();
            }
        }
    }

    public void Accept(TraversalContext context) { }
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

    public string Format(string indentation)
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

    public string Format(string indentation)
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

    public string Format(string indentation)
    {
        throw new NotImplementedException();
    }
}
