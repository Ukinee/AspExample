namespace Ukinee.Ddd.Extensions.Versioning.Dsl;

public class VersioningConstants
{
    public const string Versioning = "Extensions.Versioning";

    public static string VersioningFeature<TEntity, TTombstone>()
    {
        return $"{Versioning}.{typeof(TTombstone).Name}.{typeof(TEntity).Name}";
    }
}
