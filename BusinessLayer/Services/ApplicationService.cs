using BusinessLayer.Exceptions;
using DataAccessLayer.Entities;
using DataAccessLayer.TableOperationsRepository;

namespace BusinessLayer.Services;

internal class ApplicationService(
    IApplicationRepository applicationRepository,
    IResumeRepository resumeRepository,
    IVacancyRepository vacancyRepository,
    IUserRepository userRepository) : IApplicationService
{
    public async Task<ApplicationResult> CreateAsync(int resumeId, int vacancyId, string type, int callerId, string role, CancellationToken cancellationToken = default)
    {
        if (role is not ("Employee" or "Employer"))
            throw new ForbiddenOperationException("Administrators cannot send applications or offers.");
        if (type is not ("EmployeeApplication" or "EmployerOffer") || resumeId <= 0 || vacancyId <= 0)
            throw new ArgumentException("Supply positive resume/vacancy IDs and type EmployeeApplication or EmployerOffer.");
        if ((type == "EmployeeApplication" && role != "Employee") ||
            (type == "EmployerOffer" && role != "Employer"))
            throw new ForbiddenOperationException("This application type is not allowed for your role.");

        var resume = await FindResumeAsync(resumeId, cancellationToken);
        var vacancy = await FindVacancyAsync(vacancyId, cancellationToken);
        var employeeApplication = type == "EmployeeApplication";
        RequireOwner(employeeApplication ? resume.OwnerId : vacancy.OwnerId, callerId);

        var recipient = await userRepository.FindByIdAsync(employeeApplication ? vacancy.OwnerId : resume.OwnerId, cancellationToken);
        var recipientRole = employeeApplication ? "Employer" : "Employee";
        if (recipient?.Role != recipientRole)
            throw new ForbiddenOperationException("Applications and offers cannot target administrator-owned or incompatible entries.");

        var application = new Application
        {
            ResumeId = resumeId,
            VacancyId = vacancyId,
            Type = type,
            Status = "Pending",
            CreatedAt = DateTime.UtcNow
        };
        await applicationRepository.CreateAsync(application, cancellationToken);
        return ToResult(application);
    }

    public async Task RespondAsync(int id, string status, int callerId, string role, CancellationToken cancellationToken = default)
    {
        if (role is not ("Employee" or "Employer"))
            throw new ForbiddenOperationException("Administrators cannot respond to applications or offers.");
        if (status is not ("Accepted" or "Rejected"))
            throw new ArgumentException("Status must be Accepted or Rejected.");

        var application = await applicationRepository.FindByIdAsync(id, cancellationToken)
            ?? throw new ResourceNotFoundException("Application not found.");
        var employeeApplication = application.Type == "EmployeeApplication";
        if (application.Type is not ("EmployeeApplication" or "EmployerOffer"))
            throw new ConflictException("The stored application type is invalid.");

        var recipientId = employeeApplication ? application.FromVacancy.OwnerId : application.FromResume.OwnerId;
        var recipientRole = employeeApplication ? "Employer" : "Employee";
        if (role != recipientRole)
            throw new ForbiddenOperationException("Only the recipient may respond.");
        RequireOwner(recipientId, callerId);
        if (application.Status != "Pending")
            throw new ConflictException("This application has already been answered.");

        if (!await applicationRepository.TryUpdateStatusAsync(id, "Pending", status, DateTime.UtcNow, cancellationToken))
            throw new ConflictException("The application was changed or deleted before your response was saved.");
    }

    public async Task<List<ApplicationResult>> GetForResumeAsync(int resumeId, int callerId, CancellationToken cancellationToken = default)
    {
        var resume = await FindResumeAsync(resumeId, cancellationToken);
        RequireOwner(resume.OwnerId, callerId);
        var applications = await applicationRepository.GetForResumeAsync(resumeId, cancellationToken);
        return applications.Select(ToResult).ToList();
    }

    public async Task<List<ApplicationResult>> GetForVacancyAsync(int vacancyId, int callerId, CancellationToken cancellationToken = default)
    {
        var vacancy = await FindVacancyAsync(vacancyId, cancellationToken);
        RequireOwner(vacancy.OwnerId, callerId);
        var applications = await applicationRepository.GetForVacancyAsync(vacancyId, cancellationToken);
        return applications.Select(ToResult).ToList();
    }

    private async Task<Resume> FindResumeAsync(int id, CancellationToken cancellationToken) =>
        await resumeRepository.FindByIdAsync(id, cancellationToken)
        ?? throw new ResourceNotFoundException("Resume not found.");

    private async Task<Vacancy> FindVacancyAsync(int id, CancellationToken cancellationToken) =>
        await vacancyRepository.FindByIdAsync(id, cancellationToken)
        ?? throw new ResourceNotFoundException("Vacancy not found.");

    private static void RequireOwner(int ownerId, int callerId)
    {
        if (ownerId != callerId)
            throw new ForbiddenOperationException("This entry belongs to another user.");
    }

    private static ApplicationResult ToResult(Application application) =>
        new(application.Id, application.ResumeId, application.VacancyId, application.Type,
            application.Status, application.CreatedAt, application.FinishedAt);
}
