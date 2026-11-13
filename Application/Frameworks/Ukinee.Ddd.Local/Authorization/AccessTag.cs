namespace Ukinee.Ddd.Local.Authorization.Domain;

public abstract record AccessTag
{
    public abstract string ToGroupKey(string prefix);
}

