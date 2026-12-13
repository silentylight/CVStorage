namespace BusinessLayer.Services;

public interface IRegistration
{
    Task CreateAsync(string email, string password, string role, CancellationToken cancellationToken = default);
}