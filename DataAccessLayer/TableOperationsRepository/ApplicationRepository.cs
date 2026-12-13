using DataAccessLayer.Entities;
using DatabaseExceptions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.TableOperationsRepository;

internal class ApplicationRepository(AppContext context) : IApplicationRepository
{
    public Task<Application?> FindByIdAsync(int id, CancellationToken cancellationToken = default) =>
        context.Applications.AsNoTracking()
            .Include(application => application.FromResume)
            .Include(application => application.FromVacancy)
            .FirstOrDefaultAsync(application => application.Id == id, cancellationToken);

    public Task<List<Application>> GetForResumeAsync(int resumeId, CancellationToken cancellationToken = default) =>
        context.Applications.AsNoTracking().Where(application => application.ResumeId == resumeId)
            .OrderBy(application => application.Id).ToListAsync(cancellationToken);

    public Task<List<Application>> GetForVacancyAsync(int vacancyId, CancellationToken cancellationToken = default) =>
        context.Applications.AsNoTracking().Where(application => application.VacancyId == vacancyId)
            .OrderBy(application => application.Id).ToListAsync(cancellationToken);

    public async Task CreateAsync(Application application, CancellationToken cancellationToken = default)
    {
        context.Applications.Add(application);
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sql &&
            sql.Number == 2601 && sql.Message.Contains("IX_Applications_ResumeId_VacancyId"))
        {
            throw new ApplicationAlreadyExistsException(ex);
        }
    }

    public async Task<bool> TryUpdateStatusAsync(int id, string expectedStatus, string status, DateTime finishedAt, CancellationToken cancellationToken = default)
    {
        // Check and update together so two simultaneous responses cannot both finish the application.
        var changed = await context.Applications
            .Where(application => application.Id == id && application.Status == expectedStatus)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(application => application.Status, status)
                .SetProperty(application => application.FinishedAt, (DateTime?)finishedAt), cancellationToken);
        return changed == 1;
    }
}
