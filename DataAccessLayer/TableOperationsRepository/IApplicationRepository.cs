using DataAccessLayer.Entities;

namespace DataAccessLayer.TableOperationsRepository;

public interface IApplicationRepository
{
    Task<Application?> FindByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<List<Application>> GetForResumeAsync(int resumeId, CancellationToken cancellationToken = default);
    Task<List<Application>> GetForVacancyAsync(int vacancyId, CancellationToken cancellationToken = default);
    Task CreateAsync(Application application, CancellationToken cancellationToken = default);
    Task<bool> TryUpdateStatusAsync(int id, string expectedStatus, string status, DateTime finishedAt, CancellationToken cancellationToken = default);
}
