namespace Ukinee.Users.Domain.Models.Exceptions;

public class UserAlreadyExistsException : InvalidOperationException
{
    public UserAlreadyExistsException(string username) : base($"User '{username}' already exists")
    {
        
    }
}
