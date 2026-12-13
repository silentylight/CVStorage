namespace BusinessLayer.Authentication;

public interface ITokenService
{
    LoginResult CreateToken(int userId, string role);
}
