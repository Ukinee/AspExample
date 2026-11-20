namespace Ukinee.Ddd.Local.Authorization;

public abstract record AccessTag
{
    public abstract string ToGroupKey(string prefix);
}

