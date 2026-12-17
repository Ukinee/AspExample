using Microsoft.EntityFrameworkCore;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Storage.EfCore.Contracts;
using Ukinee.Ddd.Common.Synchronization.Domain;
using Ukinee.Ddd.Common.Versioning.Contracts;

namespace Ukinee.Ddd.Server.Synchronization.Storage.EfCore.Features;

public class EntityTombstoneDatabaseFeature<TTag, TIdentifier, TEntity> : IDatabaseFeature<TTag>
where TEntity : class, IEntityWithVersion<TEntity>, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
{
    public void Register(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tombstone<TIdentifier, TEntity>>(b =>
            {
                b.ToTable(Tombstone<TIdentifier, TEntity>.TableName);
                b.HasKey(e => e.Identifier);

                b.ComplexProperty(e => e.EntityIdentifier);

                b.OwnsMany(
                    t => t.Tags,
                    tagsBuilder =>
                    {
                        tagsBuilder.ToTable($"{Tombstone<TIdentifier, TEntity>.TableName}.Tags");

                        tagsBuilder.Property<Guid>("TombstoneIdentifier").HasColumnName("TombstoneIdentifier");

                        tagsBuilder.WithOwner().HasForeignKey("TombstoneIdentifier");
                        tagsBuilder.HasKey("TombstoneIdentifier", nameof(TombstoneTag.Kind), nameof(TombstoneTag.TagKey));
                        tagsBuilder.HasIndex(x => x.TagKey);
                    }
                );
            }
        );
    }
}