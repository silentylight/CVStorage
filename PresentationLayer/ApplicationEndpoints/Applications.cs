using System.ComponentModel.DataAnnotations;
using BusinessLayer.Exceptions;
using BusinessLayer.Services;
using DatabaseExceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PresentationLayer.ApplicationEndpoints;

[ApiController]
[Authorize]
[Route("/api/applications")]
public class Applications(IApplicationService applicationService) : ControllerBase
{
    public class CreateRequest
    {
        [Range(1, int.MaxValue)]
        public int ResumeId { get; set; }
        [Range(1, int.MaxValue)]
        public int VacancyId { get; set; }
        [Required]
        public string Type { get; set; } = null!;
    }

    public class ResponseRequest
    {
        [Required]
        public string Status { get; set; } = null!;
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync([FromBody] CreateRequest request, CancellationToken cancellationToken = default)
    {
        if (!TryGetCallerId(out var callerId))
            return Unauthorized();

        try
        {
            var result = await applicationService.CreateAsync(request.ResumeId, request.VacancyId, request.Type, callerId, CallerRole, cancellationToken);
            // There is no individual GET application route in the collection, so no Location is invented.
            return StatusCode(StatusCodes.Status201Created, result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (ResourceNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (ForbiddenOperationException ex)
        {
            return StatusCode(StatusCodes.Status403Forbidden, ex.Message);
        }
        catch (ApplicationAlreadyExistsException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpPatch("{id:int}")]
    public async Task<IActionResult> RespondAsync(int id, [FromBody] ResponseRequest request, CancellationToken cancellationToken = default)
    {
        if (!TryGetCallerId(out var callerId))
            return Unauthorized();

        try
        {
            await applicationService.RespondAsync(id, request.Status, callerId, CallerRole, cancellationToken);
            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (ResourceNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (ForbiddenOperationException ex)
        {
            return StatusCode(StatusCodes.Status403Forbidden, ex.Message);
        }
        catch (ConflictException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpGet("/api/resumes/{id:int}/applications")]
    public async Task<IActionResult> GetForResumeAsync(int id, CancellationToken cancellationToken = default)
    {
        if (!TryGetCallerId(out var callerId))
            return Unauthorized();

        try
        {
            return Ok(await applicationService.GetForResumeAsync(id, callerId, cancellationToken));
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

    [HttpGet("/api/vacancies/{id:int}/applications")]
    public async Task<IActionResult> GetForVacancyAsync(int id, CancellationToken cancellationToken = default)
    {
        if (!TryGetCallerId(out var callerId))
            return Unauthorized();

        try
        {
            return Ok(await applicationService.GetForVacancyAsync(id, callerId, cancellationToken));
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
