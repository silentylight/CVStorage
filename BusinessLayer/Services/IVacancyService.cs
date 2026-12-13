namespace BusinessLayer.Services;

public interface IVacancyService
{
    Task<List<VacancyResult>> GetAllAsync(string? search, string? sort, CancellationToken cancellationToken = default);
    Task<VacancyResult> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<VacancyResult> CreateAsync(string title, string description, int callerId, string role, CancellationToken cancellationToken = default);
    Task UpdateAsync(int id, string title, string description, int callerId, string role, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, int callerId, string role, CancellationToken cancellationToken = default);
}
