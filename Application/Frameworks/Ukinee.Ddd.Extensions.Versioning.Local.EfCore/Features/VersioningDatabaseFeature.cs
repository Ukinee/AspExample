using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Ukinee.Ddd.Local.EfCore.Contracts;

namespace Ukinee.Ddd.Extensions.Versioning.EfCore.Features;

public class ChangeSequenceEntry
{
    [MaxLength(128)] public required string Tag { get; init; }

    public required long Value { get; init; }
}

public static class ChangeSequenceEntryUtils<TTag>
{
    public static string Key => typeof(TTag).Name;
    public static string TableName => "__ChangeSequence";
}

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
