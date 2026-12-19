using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.Identifiers.Attributes;
using Ukinee.Ddd.Common.SignalR;
using Ukinee.Ddd.Common.Transport.HttpClient.Domain;
using Ukinee.Ddd.Server.Storage.Authorization.Contracts;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Infrastructure.Ddd.Tests.Domain.Cookies;

[Identifier(nameof(UserGuid), nameof(Hash))]
[ApiIdentifier]
public readonly partial record struct CookieIdentifier
{
    public required string Hash { get; init; }

    public required Guid UserGuid { get; init; }

    public static CookieIdentifier Create(UserContext userContext, string hash)
    {
        return Create(userContext.Guid, hash);
    }
}

public record CreateCookieRequest : ITransportPayload
{
    public static string RouteKey => "create-cookie";
    public required int Calories { get; init; }
}

public record UpdateCookieRequest : ITransportPayload
{
    public static string RouteKey => "update-cookie-calories";

    public required int Calories { get; init; }
}

public record CookieResponse
{
    public required CookieIdentifier Identifier { get; init; }

    public required int Calories { get; init; }
    public required bool IsAvailableForPublicRead { get; init; }
}

public record CookieSignalRRequest(Guid Identifier) : ISignalRSubscribeRequest;

[HasIdentifier(typeof(CookieIdentifier))]
public partial record Cookie : IEntity<CookieIdentifier>, IEntityWithPublicRead<Cookie>
{
    public required partial CookieIdentifier Identifier { get; init; }

    public required int Calories { get; init; }
    public required bool IsAvailableForPublicRead { get; init; }

    public Cookie OpenPublicRead()
    {
        throw new NotImplementedException();
    }

    public Cookie ClosePublicRead()
    {
        throw new NotImplementedException();
    }
}
