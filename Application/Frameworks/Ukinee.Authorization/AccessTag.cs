namespace Ukinee.Infrastructure.Ddd.Common.Authorization.Domain;

public abstract record AccessTag
{
    public sealed record Public() : AccessTag
    {
        public override string ToGroupKey(string prefix)
        {
            return $"{prefix}.Public";
        }
    }

    public sealed record Owner(Guid OwnerGuid) : AccessTag
    {
        public override string ToGroupKey(string prefix)
        {
            return $"{prefix}.Owner.{OwnerGuid}";
        }
    }

    public sealed record Shared(Guid UserGuid) : AccessTag
    {
        public override string ToGroupKey(string prefix)
        {
            return $"{prefix}.Shared.{UserGuid}";
        }
    }

    public sealed record Roles(string CanonicalRolesKey) : AccessTag
    {
        public override string ToGroupKey(string prefix)
        {
            return $"{prefix}.Roles.{CanonicalRolesKey}";
        }
    }

    public abstract string ToGroupKey(string prefix);
}
