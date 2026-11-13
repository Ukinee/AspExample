using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.External.Api.Utils;

public static class RequestOptionsKeys
{
    public static readonly HttpRequestOptionsKey<UserContext> UserContext = new("UserContext");
}