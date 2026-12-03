using Microsoft.EntityFrameworkCore;
using Ukinee.Ddd.Extensions.Versioning.EfCore.Domain;
using Ukinee.Ddd.Local.EfCore.Contracts;

namespace Ukinee.Ddd.Extensions.Versioning.EfCore.Features;

public class VersioningDatabaseFeature<TTag> : IDatabaseFeature<TTag>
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
