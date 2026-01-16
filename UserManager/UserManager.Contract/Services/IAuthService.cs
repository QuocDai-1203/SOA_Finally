using UserManager.Contract.Models;
using BCrypt.Net;

namespace UserManager.Contract.Services
{
    public interface IAuthService
    {
        Task<User> RegisterAsync(RegisterRequest request);
        Task<string> LoginAsync(LoginRequest request);
    }
}