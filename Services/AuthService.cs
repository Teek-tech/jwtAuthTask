using System.Linq;
using JwtAuthApiTask.DTOs;
using JwtAuthApiTask.Models;
using JwtAuthApiTask.Repositories;
using JwtAuthApiTask.Helpers;
using BCrypt.Net;

namespace JwtAuthApiTask.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _users;
        private readonly IJwtUtils _jwt;

        public AuthService(IUserRepository users, IJwtUtils jwt)
        {
            _users = users;
            _jwt = jwt;
        }

        public async Task RegisterAsync(RegisterDto dto)
        {
            var existing = await _users.GetByEmailAsync(dto.Email);
            if (existing != null)
                throw new ApplicationException("Email already in use.");

            var user = new User
            {
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                FirstName = dto.FirstName,
                LastName = dto.LastName
            };

            await _users.AddAsync(user);
            await _users.SaveChangesAsync();
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto dto, string ipAddress)
        {
            var user = await _users.GetByEmailAsync(dto.Email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                throw new ApplicationException("Invalid credentials.");

            var accessToken = _jwt.GenerateAccessToken(user);
            var refreshToken = _jwt.GenerateRefreshToken(ipAddress);

            user.RefreshTokens.Add(refreshToken);
            await _users.SaveChangesAsync();

            return new AuthResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken.Token
            };
        }

        public async Task<AuthResponseDto?> RefreshTokenAsync(string token, string ipAddress)
        {
            if (string.IsNullOrEmpty(token)) return null;
            var user = await _users.GetByRefreshTokenAsync(token);
            if (user == null) return null;

            var refreshToken = user.RefreshTokens.Single(t => t.Token == token);
            if (refreshToken.Revoked || refreshToken.Expires < DateTime.UtcNow) return null;

            refreshToken.Revoked = true;
            var newRefreshToken = _jwt.GenerateRefreshToken(ipAddress);
            user.RefreshTokens.Add(newRefreshToken);
            await _users.SaveChangesAsync();

            var newAccessToken = _jwt.GenerateAccessToken(user);
            return new AuthResponseDto { AccessToken = newAccessToken, RefreshToken = newRefreshToken.Token };
        }

        public async Task LogoutAsync(string token)
        {
            if (string.IsNullOrEmpty(token)) return;
            var user = await _users.GetByRefreshTokenAsync(token);
            if (user == null) return;
            var refreshToken = user.RefreshTokens.Single(t => t.Token == token);
            refreshToken.Revoked = true;
            await _users.SaveChangesAsync();
        }
    }
}
