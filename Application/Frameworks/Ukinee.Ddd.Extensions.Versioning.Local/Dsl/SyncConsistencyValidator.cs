using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.Extensions.Versioning.Dsl;

namespace Ukinee.Ddd.Extensions.Versioning.Local.Dsl;

public static class SyncConsistencyValidatorHelper
{
    public static void AddIfNotExists<TTag, TIdentifier, TEntity>(IEntityModuleNode moduleNode, DeclarationPlace declarationPlace)
    where TEntity : class, IEntity<TIdentifier>
    where TIdentifier : struct, IEquatable<TIdentifier>
    {
        if (moduleNode.CrossFeatureValidators.OfType<SyncConsistencyValidator<TTag, TIdentifier, TEntity>>().Any())
            return;

        var validator = new SyncConsistencyValidator<TTag, TIdentifier, TEntity>(moduleNode, declarationPlace);

        moduleNode.CrossFeatureValidators.Add(validator);
    }
}

public sealed class SyncConsistencyValidator<TTag, TIdentifier, TEntity> : IValidatorNode
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
{
    private readonly IEntityModuleNode _storageModule;
    public DeclarationPlace DeclarationPlace { get; }

    public SyncConsistencyValidator(IEntityModuleNode storageModule, DeclarationPlace place)
    {
        _storageModule = storageModule;
        DeclarationPlace = place;
    }

    public void Validate(IDiagnosticSink sink, RegistrationPolicy policy)
    {
        var hasSot = _storageModule.Traverse().OfType<ISynchronizationSotNode>().Any();
        var hasConsumers = _storageModule.Traverse().OfType<ISynchronizationSotConsumerNode>().Any();
        var hasClientNotification = _storageModule.Traverse().OfType<IClientSyncNotificationSourceNode>().Any();

        if (hasConsumers && !hasSot)
            sink.Report(new SyncConsumerWithoutSourceOfTruthDiagnostic<TTag, TIdentifier, TEntity>(_storageModule));

        if (!hasClientNotification)
            sink.Report(new NoClientSyncNotificationSource<TTag, TIdentifier, TEntity>(_storageModule));

        if (hasSot && !hasConsumers)
            sink.Report(new SourceOfTruthWithoutConsumersDiagnostic<TTag, TIdentifier, TEntity>(_storageModule));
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
    public object Source { get; }

    public string Format(IndentationHelper helper)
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
    public object Source { get; }

    public string Format(IndentationHelper helper)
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
    public object Source { get; }

    public string Format(IndentationHelper helper)
    {
        throw new NotImplementedException();
    }
}
