using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;

// ReSharper disable once CheckNamespace
namespace Ukinee.Ddd.DependencyInjection.Core
{
    public class LocalStorageEntityModule<TTag, TIdentifier, TEntity>(DeclarationPlace declarationPlace) : DslNode<DslNode>(declarationPlace), IStorageNode
    where TEntity : class, IEntity<TIdentifier>
    where TIdentifier : struct, IEquatable<TIdentifier>
    {
        public List<Action<IServiceCollection>> UserServices { get; } = [];
        
        public override void Validate(IDiagnosticSink sink, RegistrationPolicy registrationPolicy)
        {
        }
    }

    public class InMemoryStorageEntityModule<TTag, TIdentifier, TEntity>(DeclarationPlace declarationPlace)
        : LocalStorageEntityModule<TTag, TIdentifier, TEntity>(declarationPlace)
    where TEntity : class, IEntity<TIdentifier>
    where TIdentifier : struct, IEquatable<TIdentifier>;

    public class HardDeletionDatabaseStorageEntityModule<TTag, TIdentifier, TEntity>(DeclarationPlace declarationPlace)
        : LocalStorageEntityModule<TTag, TIdentifier, TEntity>(declarationPlace)
    where TEntity : class, IEntity<TIdentifier>
    where TIdentifier : struct, IEquatable<TIdentifier>;

    public class SoftDeletionDatabaseStorageEntityModule<TTag, TIdentifier, TEntity>(DeclarationPlace declarationPlace)
        : LocalStorageEntityModule<TTag, TIdentifier, TEntity>(declarationPlace)
    where TEntity : class, IEntity<TIdentifier>
    where TIdentifier : struct, IEquatable<TIdentifier>;
}
