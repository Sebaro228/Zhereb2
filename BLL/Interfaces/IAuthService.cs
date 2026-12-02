using BLL.DTOs;

namespace BLL.Interfaces
{
    public interface IAuthService
    {
        Task<(bool success, string message, AuthResponse? response)> LoginAsync(LoginRequest login);
        Task<(bool success, string message, AuthResponse? response)> RefreshTokenAsync(string token);
        Task<(bool success, string message)> RegisterAsync(RegisterRequest register);
    }
}
