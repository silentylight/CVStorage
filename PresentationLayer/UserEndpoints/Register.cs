using BusinessLayer.Services;
using DatabaseExceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace PresentationLayer.UserEndpoints;

[ApiController]
[AllowAnonymous]
[Route("/api/auth/register")]
public class Register(IRegistration registration) : ControllerBase
{
    public class RegistrationRequest
    {
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string Role { get; set; } = null!;
    }
    [HttpPost]
    public async Task<IActionResult> CreateAsync(
        [FromBody] RegistrationRequest requestBody,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await registration.CreateAsync(requestBody.Email, requestBody.Password, requestBody.Role,
                cancellationToken);
            return Created();
        }
        catch (FormatException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (EmailAlreadyExistsException ex)
        {
            return Conflict(ex.Message);
        }
    }
}