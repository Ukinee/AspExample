using System.Data.Entity.Core.Objects.DataClasses;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Identifiers.Attributes;
using Ukinee.Ddd.Extensions.Versioning.Contracts;
using Ukinee.Ddd.Local.Extensions.Authorization.Domain;
using Ukinee.Ddd.SignalR.Server.Contracts;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Infrastructure.Ddd.Tests.Domain.Announcements;

public class CreateAnnouncementRequest
{
    public required string Contents { get; init; }
}

public class UpdateAnnouncementContentsRequest
{
    public required string Contents { get; init; }
}

public class AnnouncementResponse
{
    public required AnnouncementIdentifier Identifier { get; init; }
    public required bool IsAvailableForPublicRead { get; init; }

    public required string Contents { get; init; }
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

    public long GlobalVersion { get; }
    public int Cursor { get; }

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
