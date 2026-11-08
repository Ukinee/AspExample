using System.ComponentModel.DataAnnotations;

namespace Ukinee.Infrastructure.Ddd.Local.EfCore.Versioning.Domain;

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