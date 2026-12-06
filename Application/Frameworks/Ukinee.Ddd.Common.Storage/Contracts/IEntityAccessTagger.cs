using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Storage.Authorization;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Common.Storage.Contracts;

public static class AccessTagPrefix<TTag, TEntity>
{
    public static string Prefix => $"{typeof(TTag).Name}.{typeof(TEntity).Name}";

    public static string Feature(string feature)
    {
        return  $"{typeof(TTag).Name}.{typeof(TEntity).Name}.{feature}";
    }
}

public interface IEntityAccessTagger<TIdentifier, TEntity>
where TEntity : IEntity<TIdentifier>
{
    IReadOnlyCollection<AccessTag> GetTags(TEntity entity);
    IReadOnlyCollection<AccessTag> GetTags(UserContext user);
}
