using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;

namespace Ukinee.Ddd.Extensions.Replication.Dsl;

public static class EntityDefinitionExtensions
{
    extension<TTag, TIdentifier, TEntity>(EntityDefinition<TTag, TIdentifier, TEntity> definition)
    where TIdentifier : struct, IEquatable<TIdentifier>
    where TEntity : class, IEntity<TIdentifier>
    {
        
        public EntityDefinition<TTag, TIdentifier, TEntity> RegisterTransportToStoreReplication()
        {
        }
    }
}
