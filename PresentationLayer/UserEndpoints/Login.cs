using System.Security.Authentication;
using BusinessLayer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PresentationLayer.UserEndpoints;

[ApiController]
[AllowAnonymous]
[Route("/api/auth/login")]
public class Login(IUserLogin userLogin) : ControllerBase
{
    public class LoginRequest
    {
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
    }

    [HttpPost]
    public async Task<IActionResult> LoginAsync(
        [FromBody] LoginRequest loginRequest,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await userLogin.LoginAsync(loginRequest.Email, loginRequest.Password, cancellationToken);
            Response.Headers.CacheControl = "no-store";
            return Ok(result);
        }
        catch (FormatException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidCredentialException ex)
        {
            return Unauthorized(ex.Message);
        }
    }
}
