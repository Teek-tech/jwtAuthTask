using JwtAuthApiTask.DTOs;

namespace JwtAuthApiTask.Services
{
    public interface IAuthService
    {
        Task RegisterAsync(RegisterDto dto);
        Task<AuthResponseDto> LoginAsync(LoginDto dto, string ipAddress);
        Task<AuthResponseDto?> RefreshTokenAsync(string token, string ipAddress);
        Task LogoutAsync(string token);
    }
}
