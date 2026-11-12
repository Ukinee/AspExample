using Ukinee.Infrastructure.Ddd.Common.Authorization.Domain;
using Ukinee.Infrastructure.Ddd.Common.Entities;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Infrastructure.Ddd.Common.Authorization;

public interface IAuthorizationTagger<TIdentifier, TEntity>
where TEntity : IEntity<TIdentifier>
{
    IReadOnlyCollection<AccessTag> GetTags(TEntity entity);
    IReadOnlyCollection<AccessTag> GetTags(UserContext user);
}
