using System;
using System.Threading.Tasks;

namespace CarCrash;

public interface IUserRepository
{
    Task<AuthResult> UserValidationAsync(string username, string passwordHash, DateTime currentdate);
    Task<AuthResult> UserRegisterAsync(string username, string passwordHash, DateTime currentdate);
    Task<UsernameLookup> LookupUsernameAsync(string username);
    Task<int?> GetUserIdAsync(string username, string passwordHash);
}