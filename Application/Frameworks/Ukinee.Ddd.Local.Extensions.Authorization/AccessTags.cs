using Ukinee.Ddd.Local.Authorization;
using Ukinee.Ddd.Local.Extensions.Authorization.Domain;

namespace Ukinee.Ddd.Local.Extensions.Authorization;

public sealed record AccessTagPublic() : AccessTag
{
    public override string ToGroupKey(string prefix)
    {
        return $"{prefix}{Separator}Public";
    }
}

public sealed record AccessTagOwner(Guid OwnerGuid) : AccessTag
{
    public override string ToGroupKey(string prefix)
    {
        return $"{prefix}{Separator}Owner{Separator}{OwnerGuid}";
    }
}

public sealed record AccessTagShared(Guid UserGuid) : AccessTag
{
    public override string ToGroupKey(string prefix)
    {
        return $"{prefix}{Separator}Shared{Separator}{UserGuid}";
    }
}

public sealed record AccessTagRoles(string CanonicalRolesKey) : AccessTag
{
    public override string ToGroupKey(string prefix)
    {
        return $"{prefix}{Separator}Roles{Separator}{CanonicalRolesKey}";
    }
}
