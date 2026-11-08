using Microsoft.EntityFrameworkCore;
using Ukinee.Infrastructure.Ddd.Local.EfCore.Core;
using Ukinee.Infrastructure.Ddd.Local.EfCore.Versioning.Domain;

namespace Ukinee.Infrastructure.Ddd.Local.EfCore.Versioning.Features;

public class VersioningDatabaseFeature<TTag> : IEntityDatabaseFeature<TTag>
{
    public void Register(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ChangeSequenceEntry>(b =>
            {
                b.ToTable(ChangeSequenceEntryUtils<TTag>.TableName);
                b.HasKey(x => x.Tag);
                b.Property(x => x.Value).IsConcurrencyToken();

                b.HasData(
                    new ChangeSequenceEntry {
                        Tag = ChangeSequenceEntryUtils<TTag>.Key,
                        Value = 1,
                    }
                );
            }
        );
    }
}
