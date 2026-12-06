using Ukinee.Users.Common.ValueObjects;

namespace Ukinee.Users.Domain.Models.Contracts;

public interface IUserContextProvider
{
    public UserContext GetActiveUserContext();
}
