using Ukinee.Infrastructure.Ddd.Common.Entities;
using Ukinee.Infrastructure.Ddd.Common.EntityFeatures.Contracts;

namespace Ukinee.Infrastructure.Ddd.Local.EfCore.Versioning.Domain;

public class Tombstone<TIdentifier, TEntity> : IEntityWithVersion
where TEntity : class, IEntityWithVersion<TEntity>, IEntity<TIdentifier>
{
    public static string TableName => $"__Tombstones.{typeof(TEntity).Name}";
    
    public required long GlobalVersion { get; init; }
    public required int Cursor { get; init; }

    public required Guid Identifier { get; init; }
    
    public required TIdentifier EntityIdentifier { get; init; }
    public required DateTimeOffset DeletedAt { get; init; }
}
