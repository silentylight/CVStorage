using DataAccessLayer.Entities;

namespace DataAccessLayer.TableOperationsRepository;

public interface IVacancyRepository
{
    Task<List<Vacancy>> GetAllAsync(string? search, bool sortByTitle, CancellationToken cancellationToken = default);
    Task<Vacancy?> FindByIdAsync(int id, CancellationToken cancellationToken = default);
    Task CreateAsync(Vacancy vacancy, CancellationToken cancellationToken = default);
    Task UpdateAsync(Vacancy vacancy, CancellationToken cancellationToken = default);
    Task DeleteAsync(Vacancy vacancy, CancellationToken cancellationToken = default);
}
