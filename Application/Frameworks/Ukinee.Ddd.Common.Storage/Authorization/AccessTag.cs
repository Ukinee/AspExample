namespace Ukinee.Ddd.Common.Storage.Authorization;

public abstract record AccessTag
{
    protected const char Separator = '.';

    public abstract string ToGroupKey(string prefix);
}

public record SimpleAccessTag(string Value) : AccessTag
{
    public override string ToGroupKey(string prefix)
    {
        return $"{prefix}{Separator}.AllowAllTagger.{Value}";
    }
}
