using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Ddd.Common.Transport.Contracts;

public interface IBearerTokenStore
{
    public string? GetToken(UserContext userContext);
    
    public void SetToken(UserContext userContext, string token);
}
