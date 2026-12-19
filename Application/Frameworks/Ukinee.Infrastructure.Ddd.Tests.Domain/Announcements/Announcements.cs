using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Identifiers.Attributes;
using Ukinee.Ddd.Common.SignalR;
using Ukinee.Ddd.Common.Transport.HttpClient.Domain;
using Ukinee.Ddd.Common.Transport.HttpClient.Utils;
using Ukinee.Ddd.Common.Versioning.Contracts;
using Ukinee.Ddd.Server.SignalR.Contracts;
using Ukinee.Ddd.Server.Storage.Authorization.Contracts;
using Ukinee.Ddd.Server.Storage.Authorization.Domain;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Infrastructure.Ddd.Tests.Domain.Announcements;

public class CreateAnnouncementRequest : ITransportPayload
{
    public static string RouteKey => "create-announcement";

    public required string Contents { get; init; }
}

public class UpdateAnnouncementContentsRequest : ITransportPayload
{
    public static string RouteKey => "update-announcement-contents";

    public required string Contents { get; init; }
}

public class AnnouncementResponse
{
    public required AnnouncementIdentifier Identifier { get; init; }
    public required bool IsAvailableForPublicRead { get; init; }

    public required string Contents { get; init; }

    public required long GlobalVersion { get; init; }
    public required int Cursor { get; init; }
}

public record AnnouncementSignalRRequest(Guid Identifier) : ISignalRSubscribeRequest;

[ApiIdentifier]
[Identifier(nameof(UserGuid), nameof(Guid))]
public readonly partial record struct AnnouncementIdentifier
{
    public required Guid UserGuid { get; init; }
    public required Guid Guid { get; init; }

    public static AnnouncementIdentifier Create(UserContext userContext, Guid guid)
    {
        return new AnnouncementIdentifier {
            UserGuid = userContext.Guid,
            Guid = guid,
        };
    }
}

[HasIdentifier(typeof(AnnouncementIdentifier))]
public partial record Announcement : IEntity<AnnouncementIdentifier>, IEntityWithVersion<Announcement>, IEntityWithPublicRead<Announcement>
{
    public required partial AnnouncementIdentifier Identifier { get; init; }
    public required bool IsAvailableForPublicRead { get; init; }

    public long GlobalVersion { get; init; }
    public int Cursor { get; init; }

    public required string Contents { get; init; }

    public Announcement OpenPublicRead()
    {
        return this with {
            IsAvailableForPublicRead = true,
        };
    }

    public Announcement ClosePublicRead()
    {
        return this with {
            IsAvailableForPublicRead = false,
        };
    }

    public Announcement WithVersion(long version, int cursor)
    {
        throw new NotImplementedException();
    }
}
