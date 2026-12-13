using System.ComponentModel.DataAnnotations;
using BusinessLayer.Exceptions;
using BusinessLayer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PresentationLayer.VacancyEndpoints;

[ApiController]
[Authorize]
[Route("/api/vacancies")]
public class Vacancies(IVacancyService vacancyService) : ControllerBase
{
    public class VacancyRequest
    {
        [Required]
        public string Title { get; set; } = null!;
        [Required]
        public string Description { get; set; } = null!;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllAsync(
        [FromQuery] string? search, [FromQuery] string? sort, CancellationToken cancellationToken = default)
    {
        try
        {
            return Ok(await vacancyService.GetAllAsync(search, sort, cancellationToken));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            return Ok(await vacancyService.GetByIdAsync(id, cancellationToken));
        }
        catch (ResourceNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync([FromBody] VacancyRequest request, CancellationToken cancellationToken = default)
    {
        if (!TryGetCallerId(out var callerId))
            return Unauthorized();

        try
        {
            var vacancy = await vacancyService.CreateAsync(request.Title, request.Description, callerId, CallerRole, cancellationToken);
            // The Location header points to the new vacancy's GET route.
            return Created($"/api/vacancies/{vacancy.Id}", vacancy);
        }
        catch (ForbiddenOperationException ex)
        {
            return StatusCode(StatusCodes.Status403Forbidden, ex.Message);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAsync(int id, [FromBody] VacancyRequest request, CancellationToken cancellationToken = default)
    {
        if (!TryGetCallerId(out var callerId))
            return Unauthorized();

        try
        {
            await vacancyService.UpdateAsync(id, request.Title, request.Description, callerId, CallerRole, cancellationToken);
            return NoContent();
        }
        catch (ResourceNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (ForbiddenOperationException ex)
        {
            return StatusCode(StatusCodes.Status403Forbidden, ex.Message);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        if (!TryGetCallerId(out var callerId))
            return Unauthorized();

        try
        {
            await vacancyService.DeleteAsync(id, callerId, CallerRole, cancellationToken);
            return NoContent();
        }
        catch (ResourceNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (ForbiddenOperationException ex)
        {
            return StatusCode(StatusCodes.Status403Forbidden, ex.Message);
        }
    }

    private string CallerRole => User.FindFirst("role")?.Value ?? "";

    private bool TryGetCallerId(out int callerId) =>
        int.TryParse(User.FindFirst("sub")?.Value, out callerId) && callerId > 0;
}
