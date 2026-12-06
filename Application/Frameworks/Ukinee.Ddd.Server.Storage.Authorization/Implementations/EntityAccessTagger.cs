using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Storage.Authorization;
using Ukinee.Ddd.Common.Storage.Contracts;
using Ukinee.Ddd.Server.Storage.Authorization.Domain;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Server.Storage.Authorization.Implementations;

public class EntityAccessTagger<TIdentifier, TEntity>(AuthorizationPolicy<TIdentifier, TEntity> policy) : IEntityAccessTagger<TIdentifier, TEntity>
where TEntity : IEntity<TIdentifier>
{
    public IReadOnlyCollection<AccessTag> GetTags(TEntity entity)
    {
        return policy.EntityTagsFactory.Invoke(entity);
    }

    public IReadOnlyCollection<AccessTag> GetTags(UserContext user)
    {
        return policy.UserTagsFactory.Invoke(user).ToList();
    }
}
