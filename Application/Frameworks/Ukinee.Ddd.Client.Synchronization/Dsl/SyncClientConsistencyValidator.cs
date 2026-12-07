using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.DependencyInjection.Core;

namespace Ukinee.Ddd.Client.Synchronization.Dsl;

public static class SyncClientConsistencyValidatorHelper
{
    public static void AddIfNotExists<TTag, TIdentifier, TEntity>(IEntityModuleNode moduleNode, DeclarationPlace declarationPlace)
    where TEntity : class, IEntity<TIdentifier>
    where TIdentifier : struct, IEquatable<TIdentifier>
    {
        if (moduleNode.CrossFeatureValidators.OfType<SyncClientConsistencyValidator<TTag, TIdentifier, TEntity>>().Any())
            return;

        var validator = new SyncClientConsistencyValidator<TTag, TIdentifier, TEntity>(moduleNode, declarationPlace);

        moduleNode.CrossFeatureValidators.Add(validator);
    }
}

public class SyncClientConsistencyValidator<TTag, TIdentifier, TEntity>(IEntityModuleNode moduleNode, DeclarationPlace declarationPlace) : IValidatorNode
{
    public DeclarationPlace DeclarationPlace { get; } = declarationPlace;

    public void Validate(IDiagnosticSink sink, RegistrationPolicy policy)
    {
        var store = moduleNode.Traverse().OfType<IClientSynchronizationStore>().FirstOrDefault();
        var notificationSource = moduleNode.Traverse().OfType<IClientSynchronizationNotificationSource>().FirstOrDefault();
        var executor = moduleNode.Traverse().OfType<IClientSynchronizationExecutor>().FirstOrDefault();

        if (store == null && notificationSource == null && executor == null)
            throw new NotImplementedException(1.ToString());

        if (store != null && notificationSource == null && executor != null)
            throw new NotImplementedException(2.ToString());

        if (executor == null)
            throw new NotImplementedException(3.ToString());

        if (store == null)
            throw new NotImplementedException(4.ToString());
    }
}
