namespace Ukinee.Users.Domain.Models.Contracts;

public interface IUserTokenFactory
{
    public string Generate(User user);
}
