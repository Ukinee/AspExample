using Ukinee.Ddd.Common.Transport.Contracts;
using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Infrastructure.Ddd.Tests.EndToEnd.Client.Services;

public class TestingUserTokenStore : IBearerTokenStore
{
    private readonly Dictionary<Guid, string> _store = [];

    public string? GetToken(UserContext userContext)
    {
        return _store.GetValueOrDefault(userContext.Guid);
    }

    public void SetToken(UserContext userContext, string token)
    {
        _store[userContext.Guid] = token;
    }
}
