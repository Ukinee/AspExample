using Ukinee.Users.Domain.Models.ValueObjects;

namespace Ukinee.Users.Domain.Models.Contracts;

public interface IUserFactory
{
    public User Create(UserCredentials credentials);
    public User UpdateHash(User old, UserCredentials credentials);
}
