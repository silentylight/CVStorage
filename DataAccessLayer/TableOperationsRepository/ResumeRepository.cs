using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.TableOperationsRepository;

internal class ResumeRepository(AppContext context) : IResumeRepository
{
    public Task<List<Resume>> GetAllAsync(string? position, bool sortByPosition, CancellationToken cancellationToken = default)
    {
        var query = context.Resumes.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(position))
            query = query.Where(resume => resume.Position.Contains(position));

        return (sortByPosition
                ? query.OrderBy(resume => resume.Position).ThenBy(resume => resume.Id)
                : query.OrderBy(resume => resume.Id))
            .ToListAsync(cancellationToken);
    }

    public Task<Resume?> FindByIdAsync(int id, CancellationToken cancellationToken = default) =>
        context.Resumes.FirstOrDefaultAsync(resume => resume.Id == id, cancellationToken);

    public async Task CreateAsync(Resume resume, CancellationToken cancellationToken = default)
    {
        context.Resumes.Add(resume);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Resume resume, CancellationToken cancellationToken = default)
    {
        context.Resumes.Update(resume);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Resume resume, CancellationToken cancellationToken = default)
    {
        context.Resumes.Remove(resume);
        await context.SaveChangesAsync(cancellationToken);
    }
}
