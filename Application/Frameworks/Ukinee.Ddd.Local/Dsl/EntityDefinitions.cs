using Ukinee.Ddd.Common.Entities;

// ReSharper disable once CheckNamespace
namespace Ukinee.Ddd.DependencyInjection.Core
{
    public class LocalStorageEntityModule<TTag, TIdentifier, TEntity>(DeclarationPlace declarationPlace) : DslNode<FeatureAggregate>(declarationPlace)
    where TEntity : class, IEntity<TIdentifier>
    where TIdentifier : struct, IEquatable<TIdentifier>
    {
        public override void Validate(IDiagnosticSink sink, RegistrationPolicy registrationPolicy)
        {
        }
    }

    public class InMemoryEntityModule<TTag, TIdentifier, TEntity> : LocalStorageEntityModule<TTag, TIdentifier, TEntity>
    where TEntity : class, IEntity<TIdentifier>
    where TIdentifier : struct, IEquatable<TIdentifier>
    {
        public InMemoryEntityModule(DeclarationPlace declarationPlace) : base(declarationPlace) { }
    }

    public class HardDeletionDatabaseEntityModule<TTag, TIdentifier, TEntity>(DeclarationPlace declarationPlace)
        : LocalStorageEntityModule<TTag, TIdentifier, TEntity>(declarationPlace)
    where TEntity : class, IEntity<TIdentifier>
    where TIdentifier : struct, IEquatable<TIdentifier>;

    public class SoftDeletionDatabaseEntityModule<TTag, TIdentifier, TEntity>(DeclarationPlace declarationPlace)
        : LocalStorageEntityModule<TTag, TIdentifier, TEntity>(declarationPlace)
    where TEntity : class, IEntity<TIdentifier>
    where TIdentifier : struct, IEquatable<TIdentifier>;
}
