using BusinessLayer.Authentication;

namespace BusinessLayer.Services;

public interface IUserLogin
{
    Task<LoginResult> LoginAsync(string email, string password, CancellationToken cancellationToken = default);
}
