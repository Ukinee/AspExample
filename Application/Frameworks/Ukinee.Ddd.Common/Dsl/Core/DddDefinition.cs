using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.DependencyInjection.Core;

namespace Ukinee.Ddd.Common.Dsl.Core;

public class DddDefinition<TIdentifier, TEntity>(DeclarationPlace declarationPlace) : FeatureAggregate(declarationPlace)
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
{
}
