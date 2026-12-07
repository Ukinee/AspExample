using System.Net.Http;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Common.Transport.HttpClient.Utils;

public static class RequestOptionsKeys
{
    public static readonly HttpRequestOptionsKey<UserContext> UserContext = new("UserContext");
}