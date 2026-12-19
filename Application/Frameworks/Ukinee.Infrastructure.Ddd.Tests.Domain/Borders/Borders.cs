using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Identifiers.Attributes;
using Ukinee.Ddd.Common.SignalR;
using Ukinee.Ddd.Common.Transport.HttpClient.Domain;
using Ukinee.Ddd.Common.Versioning.Contracts;
using Ukinee.Ddd.Server.SignalR.Contracts;
using Ukinee.Ddd.Server.Storage.Authorization.Contracts;

namespace Ukinee.Infrastructure.Ddd.Tests.Domain.Borders;

[Identifier(nameof(Guid))]
[ApiIdentifier]
public readonly partial record struct BorderIdentifier
{
    public Guid Guid { get; init; }
}

public record CreateBorderRequest : ITransportPayload
{
    public static string RouteKey => "create-border";
    public required int Size { get; init; }
}

public record UpdateBorderRequest : ITransportPayload
{
    public static string RouteKey => "update-border-size";
    public required int Size { get; init; }
}

public record BorderResponse
{
    public required BorderIdentifier Identifier { get; init; }
    public required int Size { get; init; }
    public required bool IsAvailableForPublicRead { get; init; }
}

public record BorderSignalRRequest(Guid Identifier) : ISignalRSubscribeRequest;

[HasIdentifier(typeof(BorderIdentifier))]
public partial record Border : IEntity<BorderIdentifier>, IEntityWithVersion<Border>, IEntityWithPublicRead<Border>
{
    public required partial BorderIdentifier Identifier { get; init; }
    
    public long GlobalVersion { get; private init; }
    public int Cursor { get; }

    public required int Size { get; init; }
    public required bool IsAvailableForPublicRead { get; init; }

    public Border OpenPublicRead()
    {
        throw new NotImplementedException();
    }

    public Border ClosePublicRead()
    {
        throw new NotImplementedException();
    }

    public Border WithVersion(long version, int cursor)
    {
        return this with {
            GlobalVersion = version,
        };
    }
}
