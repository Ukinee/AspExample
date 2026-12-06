using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.DependencyInjection.Utils;

namespace Ukinee.Ddd.Common.Dsl.Core;

public class DddDefinition<TIdentifier, TEntity>(
    DeclarationPlace declarationPlace,
    IEntityModuleNode parent
) : ServiceFeatureAggregateNode(declarationPlace, parent)
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>;

public class SourceOfTruthAggregate : FeatureAggregate<ServiceFeatureDefinition>
{
    public void Register(IServiceCollection serviceCollection, RegistrationPolicy policy)
    {
        foreach (var feature in Features)
        {
            var services = feature.Compile();

            PayloadHelper.AddFiltered(serviceCollection, policy, services.Select(x => x.ServiceDescriptor));
        }
    }
}
