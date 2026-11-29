namespace Ukinee.Ddd.Extensions.Replication.Dsl;

public class ReplicationConstants
{
    public const string Replication = "Extensions.Replication";

    public static string ReplicationFeature<TEntity>()
    {
        return $"{Replication}.{typeof(TEntity).Name}";
    }
}
