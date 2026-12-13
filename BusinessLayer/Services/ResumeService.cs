using BusinessLayer.Exceptions;
using DataAccessLayer.Entities;
using DataAccessLayer.TableOperationsRepository;

namespace BusinessLayer.Services;

internal class ResumeService(IResumeRepository resumeRepository) : IResumeService
{
    public async Task<List<ResumeResult>> GetAllAsync(string? position, string? sort, CancellationToken cancellationToken = default)
    {
        if (sort is not (null or "" or "id" or "position"))
            throw new ArgumentException("Sort must be 'id' or 'position'.");

        var resumes = await resumeRepository.GetAllAsync(position?.Trim(), sort == "position", cancellationToken);
        return resumes.Select(ToResult).ToList();
    }

    public async Task<ResumeResult> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        ToResult(await FindRequiredAsync(id, cancellationToken));

    public async Task<ResumeResult> CreateAsync(string position, string description, int callerId, string role, CancellationToken cancellationToken = default)
    {
        RequireWriter(role);
        Validate(position, description);
        var resume = new Resume
        {
            Position = position.Trim(),
            Description = description.Trim(),
            OwnerId = callerId
        };
        await resumeRepository.CreateAsync(resume, cancellationToken);
        return ToResult(resume);
    }

    public async Task UpdateAsync(int id, string position, string description, int callerId, string role, CancellationToken cancellationToken = default)
    {
        if (role != "Employee")
            throw new ForbiddenOperationException("Only an Employee may edit their own resume.");

        var resume = await FindRequiredAsync(id, cancellationToken);
        RequireOwner(resume, callerId);
        Validate(position, description);
        resume.Position = position.Trim();
        resume.Description = description.Trim();
        await resumeRepository.UpdateAsync(resume, cancellationToken);
    }

    public async Task DeleteAsync(int id, int callerId, string role, CancellationToken cancellationToken = default)
    {
        RequireWriter(role);
        var resume = await FindRequiredAsync(id, cancellationToken);
        if (role != "Administrator")
            RequireOwner(resume, callerId);

        await resumeRepository.DeleteAsync(resume, cancellationToken);
    }

    private async Task<Resume> FindRequiredAsync(int id, CancellationToken cancellationToken) =>
        await resumeRepository.FindByIdAsync(id, cancellationToken)
        ?? throw new ResourceNotFoundException("Resume not found.");

    private static void RequireWriter(string role)
    {
        if (role is not ("Employee" or "Administrator"))
            throw new ForbiddenOperationException("Only Employees and Administrators may create or delete resumes.");
    }

    private static void RequireOwner(Resume resume, int callerId)
    {
        if (resume.OwnerId != callerId)
            throw new ForbiddenOperationException("This resume belongs to another user.");
    }

    private static void Validate(string position, string description)
    {
        if (string.IsNullOrWhiteSpace(position) || string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Position and description must not be empty.");
    }

    private static ResumeResult ToResult(Resume resume) =>
        new(resume.Id, resume.Position, resume.Description, resume.OwnerId);
}
