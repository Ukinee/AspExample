using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Local.Authorization;
using Ukinee.Ddd.Local.Contracts;
using Ukinee.Ddd.Local.Extensions.Authorization.Domain;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Local.Extensions.Authorization.Implementations;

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
