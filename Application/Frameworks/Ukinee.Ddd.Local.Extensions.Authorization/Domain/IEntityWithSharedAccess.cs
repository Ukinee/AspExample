using System.Collections.Immutable;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Local.Extensions.Authorization.Domain;

public interface IEntityWithSharedAccess<out TSelf>
{
    public ImmutableArray<Guid> SharedUserGuids { get; }

    public TSelf AddSharedUser(UserContext userContext);
    public TSelf RemoveSharedUser(UserContext userContext);
}
