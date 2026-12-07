using System.IO;

namespace Ukinee.Ddd.Common.Transport.HttpClient.Domain.ValueObjects;

public class FormFileInfo
{
    public required Stream File { get; init; }
    public required string FileName { get; init; }
}
