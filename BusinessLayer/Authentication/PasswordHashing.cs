using System.Security.Cryptography;
using System.Text;

namespace BusinessLayer.Authentication;
internal static class PasswordHashing
{
    public static string Hash(string password) =>
        Convert.ToBase64String(SHA3_256.HashData(Encoding.UTF8.GetBytes(password)));
}
