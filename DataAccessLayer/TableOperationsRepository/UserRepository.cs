using DataAccessLayer.Entities;
using DatabaseExceptions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.TableOperationsRepository;

internal class UserRepository(AppContext context) : IUserRepository
{
    public Task<User?> FindByIdAsync(int id, CancellationToken cancellationToken = default) =>
        context.Users.FirstOrDefaultAsync(user => user.Id == id, cancellationToken);

    public async Task<User?> FindByEmailAsync(string email,CancellationToken cancellationToken = default)
    {
        return await context.Users.Where(u => u.Email == email).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task CreateAsync(User user, CancellationToken cancellationToken = default)
    {
        await context.Users.AddAsync(user, cancellationToken);

        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }

        catch (DbUpdateException ex) when (ex.InnerException is SqlException sql &&
                                           sql.Number == 2601 &&
                                           sql.Message.Contains("IX_Users_Email"))
        {
            throw new EmailAlreadyExistsException(ex);
        }
    }
}