namespace Ukinee.Users.Domain.Models.Exceptions;

public class InvalidCredentialsException : InvalidOperationException
{
    public InvalidCredentialsException( string username)
    {
        Username = username;
    }

    public string Username { get; }
}
