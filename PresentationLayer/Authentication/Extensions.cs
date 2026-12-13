using System.Security.Cryptography;
using System.Text;
using BusinessLayer.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace PresentationLayer.Authentication;

internal static class Extensions
{
    public static IServiceCollection AddTokenAuthentication(
        this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        var issuer = configuration["Jwt:Issuer"] ?? "ApplicationAndCvStorage";
        var audience = configuration["Jwt:Audience"] ?? "ApplicationAndCvStorage.Client";
        var configuredKey = configuration["Jwt:SigningKey"];
        byte[] keyBytes;

        if (string.IsNullOrWhiteSpace(configuredKey))
        {
            if (!environment.IsDevelopment())
                throw new InvalidOperationException("Configure Jwt:SigningKey with at least 32 UTF-8 bytes.");
            
            keyBytes = RandomNumberGenerator.GetBytes(32);
        }
        else
        {
            keyBytes = Encoding.UTF8.GetBytes(configuredKey);
            if (keyBytes.Length < 32)
                throw new InvalidOperationException("Jwt:SigningKey must contain at least 32 UTF-8 bytes.");
        }

        var key = new SymmetricSecurityKey(keyBytes);
        services.AddSingleton<ITokenService>(new JwtTokenService(
            new SigningCredentials(key, SecurityAlgorithms.HmacSha256), issuer, audience));

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = key,
                    ValidateIssuer = true,
                    ValidIssuer = issuer,
                    ValidateAudience = true,
                    ValidAudience = audience,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero,
                    NameClaimType = "sub",
                    RoleClaimType = "role",
                    ValidAlgorithms = [SecurityAlgorithms.HmacSha256]
                };
            });
        services.AddAuthorization();
        return services;
    }
}
