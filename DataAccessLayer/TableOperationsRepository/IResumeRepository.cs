using DataAccessLayer.Entities;

namespace DataAccessLayer.TableOperationsRepository;

public interface IResumeRepository
{
    Task<List<Resume>> GetAllAsync(string? position, bool sortByPosition, CancellationToken cancellationToken = default);
    Task<Resume?> FindByIdAsync(int id, CancellationToken cancellationToken = default);
    Task CreateAsync(Resume resume, CancellationToken cancellationToken = default);
    Task UpdateAsync(Resume resume, CancellationToken cancellationToken = default);
    Task DeleteAsync(Resume resume, CancellationToken cancellationToken = default);
}
