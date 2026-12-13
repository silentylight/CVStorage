using BusinessLayer.Exceptions;
using DataAccessLayer.Entities;
using DataAccessLayer.TableOperationsRepository;

namespace BusinessLayer.Services;

internal class VacancyService(IVacancyRepository vacancyRepository) : IVacancyService
{
    public async Task<List<VacancyResult>> GetAllAsync(string? search, string? sort, CancellationToken cancellationToken = default)
    {
        if (sort is not (null or "" or "id" or "title"))
            throw new ArgumentException("Sort must be 'id' or 'title'.");

        var vacancies = await vacancyRepository.GetAllAsync(search?.Trim(), sort == "title", cancellationToken);
        return vacancies.Select(ToResult).ToList();
    }

    public async Task<VacancyResult> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        ToResult(await FindRequiredAsync(id, cancellationToken));

    public async Task<VacancyResult> CreateAsync(string title, string description, int callerId, string role, CancellationToken cancellationToken = default)
    {
        RequireWriter(role);
        Validate(title, description);
        var vacancy = new Vacancy
        {
            Title = title.Trim(),
            Description = description.Trim(),
            OwnerId = callerId
        };
        await vacancyRepository.CreateAsync(vacancy, cancellationToken);
        return ToResult(vacancy);
    }

    public async Task UpdateAsync(int id, string title, string description, int callerId, string role, CancellationToken cancellationToken = default)
    {
        if (role != "Employer")
            throw new ForbiddenOperationException("Only an Employer may edit their own vacancy.");

        var vacancy = await FindRequiredAsync(id, cancellationToken);
        RequireOwner(vacancy, callerId);
        Validate(title, description);
        vacancy.Title = title.Trim();
        vacancy.Description = description.Trim();
        await vacancyRepository.UpdateAsync(vacancy, cancellationToken);
    }

    public async Task DeleteAsync(int id, int callerId, string role, CancellationToken cancellationToken = default)
    {
        RequireWriter(role);
        var vacancy = await FindRequiredAsync(id, cancellationToken);
        if (role != "Administrator")
            RequireOwner(vacancy, callerId);

        await vacancyRepository.DeleteAsync(vacancy, cancellationToken);
    }

    private async Task<Vacancy> FindRequiredAsync(int id, CancellationToken cancellationToken) =>
        await vacancyRepository.FindByIdAsync(id, cancellationToken)
        ?? throw new ResourceNotFoundException("Vacancy not found.");

    private static void RequireWriter(string role)
    {
        if (role is not ("Employer" or "Administrator"))
            throw new ForbiddenOperationException("Only Employers and Administrators may create or delete vacancies.");
    }

    private static void RequireOwner(Vacancy vacancy, int callerId)
    {
        if (vacancy.OwnerId != callerId)
            throw new ForbiddenOperationException("This vacancy belongs to another user.");
    }

    private static void Validate(string title, string description)
    {
        if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Title and description must not be empty.");
    }

    private static VacancyResult ToResult(Vacancy vacancy) =>
        new(vacancy.Id, vacancy.Title, vacancy.Description, vacancy.OwnerId);
}
