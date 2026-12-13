namespace BusinessLayer.Services;

public interface IResumeService
{
    Task<List<ResumeResult>> GetAllAsync(string? position, string? sort, CancellationToken cancellationToken = default);
    Task<ResumeResult> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ResumeResult> CreateAsync(string position, string description, int callerId, string role, CancellationToken cancellationToken = default);
    Task UpdateAsync(int id, string position, string description, int callerId, string role, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, int callerId, string role, CancellationToken cancellationToken = default);
}
