using BusinessLayer.Authentication;
using System.Text.RegularExpressions;
using DataAccessLayer.Entities;
using DataAccessLayer.TableOperationsRepository;

namespace BusinessLayer.Services;

internal class Registration(IUserRepository userRepository) : IRegistration
{
    
    public async Task CreateAsync(string email, string password, string role, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(email) ||
            email.Length > 100 ||
            !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
        {
            throw new FormatException("Invalid email format.");
        }
        
        if (!(role is "Employee" or "Employer"))
        {
            throw new ArgumentException("Invalid role.");
        }
        
        
        var user = new User()
            {
                Email = email,
                PasswordHash =  PasswordHashing.Hash(password),
                Role = role
            };
        
        await userRepository.CreateAsync(user, cancellationToken);

    }
}