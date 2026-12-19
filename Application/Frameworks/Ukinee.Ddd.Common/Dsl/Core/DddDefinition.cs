using Ukinee.Ddd.Common.Entities;
using Ukinee.Dsl.Core.Declarations;

namespace Ukinee.Ddd.Common.Dsl.Core;

public class DddDefinition<TIdentifier, TEntity>(
    DeclarationContext declarationContext,
    IEntityModuleNode parent
) : ServiceFeatureAggregateNode(declarationContext, parent)
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>;
