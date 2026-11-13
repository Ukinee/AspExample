using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Local.Authorization.Domain;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Local.Authorization.Contracts;

public static class AccessTagPrefix<TTag, TEntity>
{
    public static string Prefix => $"{typeof(TTag).Name}.{typeof(TEntity).Name}";

    public static string Feature(string feature)
    {
        return  $"{typeof(TTag).Name}.{typeof(TEntity).Name}.{feature}";
    }
}

public interface IAccessTagger<TIdentifier, TEntity>
where TEntity : IEntity<TIdentifier>
{
    IReadOnlyCollection<AccessTag> GetTags(TEntity entity);
    IReadOnlyCollection<AccessTag> GetTags(UserContext user);
}
