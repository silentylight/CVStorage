using System.ComponentModel.DataAnnotations;
using BusinessLayer.Exceptions;
using BusinessLayer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PresentationLayer.ResumeEndpoints;

[ApiController]
[Authorize]
[Route("/api/resumes")]
public class Resumes(IResumeService resumeService) : ControllerBase
{
    public class ResumeRequest
    {
        [Required]
        public string Position { get; set; } = null!;
        [Required]
        public string Description { get; set; } = null!;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllAsync(
        [FromQuery] string? position, [FromQuery] string? sort, CancellationToken cancellationToken = default)
    {
        try
        {
            return Ok(await resumeService.GetAllAsync(position, sort, cancellationToken));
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
            return Ok(await resumeService.GetByIdAsync(id, cancellationToken));
        }
        catch (ResourceNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync([FromBody] ResumeRequest request, CancellationToken cancellationToken = default)
    {
        if (!TryGetCallerId(out var callerId))
            return Unauthorized();

        try
        {
            var resume = await resumeService.CreateAsync(request.Position, request.Description, callerId, CallerRole, cancellationToken);
            // The Location header points to the new resume's GET route.
            return Created($"/api/resumes/{resume.Id}", resume);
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
    public async Task<IActionResult> UpdateAsync(int id, [FromBody] ResumeRequest request, CancellationToken cancellationToken = default)
    {
        if (!TryGetCallerId(out var callerId))
            return Unauthorized();

        try
        {
            await resumeService.UpdateAsync(id, request.Position, request.Description, callerId, CallerRole, cancellationToken);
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
            await resumeService.DeleteAsync(id, callerId, CallerRole, cancellationToken);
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
