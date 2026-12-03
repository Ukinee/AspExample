using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;

// ReSharper disable once CheckNamespace
namespace Ukinee.Ddd.DependencyInjection.Core
{
    public interface IDatabaseStorageEntityModule<TTag, TIdentifier, TEntity>;
    
    public class LocalStorageEntityModule<TTag, TIdentifier, TEntity>(DeclarationPlace declarationPlace)
        : DslNode<DslNode>(declarationPlace), IStorageNode
    where TEntity : class, IEntity<TIdentifier>
    where TIdentifier : struct, IEquatable<TIdentifier>
    {
        public List<Action<IServiceCollection>> UserServices { get; } = [];

        public SourceOfTruthAggregate ReadAggregate { get; } = new SourceOfTruthAggregate(declarationPlace);
        public SourceOfTruthAggregate EditAggregate { get; } = new SourceOfTruthAggregate(declarationPlace);

        public override void Register(IServiceCollection serviceCollection, RegistrationPolicy policy)
        {
            base.Register(serviceCollection, policy);

            foreach (var userService in UserServices)
                userService.Invoke(serviceCollection);
        }
    }

    public class InMemoryStorageEntityModule<TTag, TIdentifier, TEntity>(DeclarationPlace declarationPlace)
        : LocalStorageEntityModule<TTag, TIdentifier, TEntity>(declarationPlace)
    where TEntity : class, IEntity<TIdentifier>
    where TIdentifier : struct, IEquatable<TIdentifier>;

    public class HardDeletionDatabaseStorageEntityModule<TTag, TIdentifier, TEntity>(DeclarationPlace declarationPlace)
        : LocalStorageEntityModule<TTag, TIdentifier, TEntity>(declarationPlace), IDatabaseStorageEntityModule<TTag, TIdentifier, TEntity>
    where TEntity : class, IEntity<TIdentifier>
    where TIdentifier : struct, IEquatable<TIdentifier>;

    public class SoftDeletionDatabaseStorageEntityModule<TTag, TIdentifier, TEntity>(DeclarationPlace declarationPlace)
        : LocalStorageEntityModule<TTag, TIdentifier, TEntity>(declarationPlace), IDatabaseStorageEntityModule<TTag, TIdentifier, TEntity>
    where TEntity : class, IEntity<TIdentifier>
    where TIdentifier : struct, IEquatable<TIdentifier>;
}
