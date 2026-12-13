using System.Security.Authentication;
using System.Text.RegularExpressions;
using BusinessLayer.Authentication;
using DataAccessLayer.TableOperationsRepository;

namespace BusinessLayer.Services;

internal class UserLogin(IUserRepository userRepository, ITokenService tokenService) : IUserLogin
{
    public async Task<LoginResult> LoginAsync(string email, string password, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(email) || email.Length > 100 ||
            !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
        {
            throw new FormatException("Invalid email format.");
        }

        var user = await userRepository.FindByEmailAsync(email, cancellationToken);
        if (user is null || password is null || user.PasswordHash != PasswordHashing.Hash(password))
        {
            throw new InvalidCredentialException("Credentials are incorrect.");
        }

        return tokenService.CreateToken(user.Id, user.Role);
    }
}
