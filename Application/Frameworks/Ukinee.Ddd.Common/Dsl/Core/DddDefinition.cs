using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.DependencyInjection.Core;

namespace Ukinee.Ddd.Common.Dsl.Core;

public class DddDefinition<TIdentifier, TEntity>(DeclarationPlace declarationPlace) : FeatureAggregate<ServiceFeatureDefinition>(declarationPlace)
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>;

public class SourceOfTruthAggregate(DeclarationPlace declarationPlace) : FeatureAggregate<ServiceFeatureDefinition>(declarationPlace);