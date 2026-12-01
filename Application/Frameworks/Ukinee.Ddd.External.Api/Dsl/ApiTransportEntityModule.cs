using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;

// ReSharper disable once CheckNamespace
namespace Ukinee.Ddd.DependencyInjection.Core
{
    public class ApiTransportEntityModule<TTag, TIdentifier, TEntity>(DeclarationPlace declarationPlace)
        : DslNode<DslNode>(declarationPlace), ITransportNode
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
}
