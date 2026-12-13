using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.TableOperationsRepository;

internal class VacancyRepository(AppContext context) : IVacancyRepository
{
    public Task<List<Vacancy>> GetAllAsync(string? search, bool sortByTitle, CancellationToken cancellationToken = default)
    {
        var query = context.Vacancies.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(vacancy => vacancy.Title.Contains(search) || vacancy.Description.Contains(search));

        return (sortByTitle
                ? query.OrderBy(vacancy => vacancy.Title).ThenBy(vacancy => vacancy.Id)
                : query.OrderBy(vacancy => vacancy.Id))
            .ToListAsync(cancellationToken);
    }

    public Task<Vacancy?> FindByIdAsync(int id, CancellationToken cancellationToken = default) =>
        context.Vacancies.FirstOrDefaultAsync(vacancy => vacancy.Id == id, cancellationToken);

    public async Task CreateAsync(Vacancy vacancy, CancellationToken cancellationToken = default)
    {
        context.Vacancies.Add(vacancy);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Vacancy vacancy, CancellationToken cancellationToken = default)
    {
        context.Vacancies.Update(vacancy);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Vacancy vacancy, CancellationToken cancellationToken = default)
    {
        context.Vacancies.Remove(vacancy);
        await context.SaveChangesAsync(cancellationToken);
    }
}
