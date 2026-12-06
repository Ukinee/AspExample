using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.DependencyInjection.Core;

namespace Ukinee.Ddd.Extensions.Versioning.Local.Dsl;

public static class SyncConsumerConsistencyValidatorHelper
{
    public static void AddIfNotExists<TTag, TIdentifier, TEntity>(IEntityModuleNode moduleNode, DeclarationPlace declarationPlace)
    where TEntity : class, IEntity<TIdentifier>
    where TIdentifier : struct, IEquatable<TIdentifier>
    {
        if (moduleNode.CrossFeatureValidators.OfType<SyncConsumerConsistencyValidator<TTag, TIdentifier, TEntity>>().Any())
            return;

        var validator = new SyncConsumerConsistencyValidator<TTag, TIdentifier, TEntity>(moduleNode, declarationPlace);

        moduleNode.CrossFeatureValidators.Add(validator);
    }
}

public class SyncConsumerConsistencyValidator<TTag, TIdentifier, TEntity>(IEntityModuleNode moduleNode, DeclarationPlace declarationPlace) : IValidatorNode
{
    public DeclarationPlace DeclarationPlace { get; } = declarationPlace;

    public void Validate(IDiagnosticSink sink, RegistrationPolicy policy)
    {
        throw new NotImplementedException();
    }
}
