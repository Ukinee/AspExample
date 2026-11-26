using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.DependencyInjection.Core;

namespace Ukinee.Ddd.Common.Dsl.Core;

public class EntityDefinition<TTag>(DeclarationPlace declarationPlace) : DslNode<IDslNode>(declarationPlace);

public sealed class EntityDefinition<TTag, TIdentifier, TEntity>(DeclarationPlace declarationPlace) : EntityDefinition<TTag>(declarationPlace)
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>;
