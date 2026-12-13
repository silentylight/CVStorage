using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using BusinessLayer.Authentication;
using Microsoft.IdentityModel.Tokens;

namespace PresentationLayer.Authentication;

internal sealed class JwtTokenService(SigningCredentials signingCredentials, string issuer, string audience)
    : ITokenService
{
    public LoginResult CreateToken(int userId, string role)
    {
        var now = DateTime.UtcNow;
        var expires = now.AddMinutes(60);
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new Claim("role", role),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
        var token = new JwtSecurityToken(issuer, audience, claims,
            notBefore: now, expires: expires, signingCredentials: signingCredentials);

        return new LoginResult(new JwtSecurityTokenHandler().WriteToken(token), expires);
    }
}
