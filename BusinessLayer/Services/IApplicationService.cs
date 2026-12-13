namespace BusinessLayer.Services;

public interface IApplicationService
{
    Task<ApplicationResult> CreateAsync(int resumeId, int vacancyId, string type, int callerId, string role, CancellationToken cancellationToken = default);
    Task RespondAsync(int id, string status, int callerId, string role, CancellationToken cancellationToken = default);
    Task<List<ApplicationResult>> GetForResumeAsync(int resumeId, int callerId, CancellationToken cancellationToken = default);
    Task<List<ApplicationResult>> GetForVacancyAsync(int vacancyId, int callerId, CancellationToken cancellationToken = default);
}
