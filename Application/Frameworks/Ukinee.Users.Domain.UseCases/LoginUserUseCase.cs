using Microsoft.AspNetCore.Identity;
using Ukinee.Users.Domain.Models.Contracts;
using Ukinee.Users.Domain.Models.Exceptions;
using Ukinee.Users.Domain.Models.ValueObjects;

namespace Ukinee.Users.Domain.UseCases;

public class LoginUserUseCase(
    IUserReader userReader,
    IUserCredentialsUpdater userCredentialsUpdater,
    IUserTokenFactory userTokenFactory,
    IPasswordHasher<Models.User> passwordHasher
)
{
    private readonly string _dummyHash = passwordHasher.HashPassword(Models.User.Dummy, "cool_dummy_password_11><23");

    public async Task<string> Execute(UserCredentials userCredentials, CancellationToken cancellationToken)
    {
        var existingUser = await userReader.FindByUsernameAsync(userCredentials.Username, cancellationToken);

        if (existingUser == null)
        {
            passwordHasher.VerifyHashedPassword(Models.User.Dummy, _dummyHash, userCredentials.Password);

            throw new InvalidCredentialsException(userCredentials.Username);
        }

        var result = passwordHasher.VerifyHashedPassword(existingUser, existingUser.Account.PasswordHash, userCredentials.Password);

        return result switch {
            PasswordVerificationResult.Success => CreateToken(existingUser),
            PasswordVerificationResult.SuccessRehashNeeded => await RehashAndCreateToken(existingUser, userCredentials, cancellationToken),
            PasswordVerificationResult.Failed => throw new InvalidCredentialsException(userCredentials.Username),
            _ => throw new ArgumentOutOfRangeException(),
        };
    }

    private string CreateToken(Models.User user)
    {
        return userTokenFactory.Generate(user);
    }

    private async Task<string> RehashAndCreateToken(Models.User user, UserCredentials credentials, CancellationToken cancellationToken)
    {
        var updatedUser = await userCredentialsUpdater.Rehash(user, credentials, cancellationToken);

        return userTokenFactory.Generate(updatedUser);
    }
}
