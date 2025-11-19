using Microsoft.AspNetCore.Mvc;
using JwtAuthApiTask.DTOs;
using JwtAuthApiTask.Services;

namespace JwtAuthApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _auth;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuthController(IAuthService auth, IHttpContextAccessor httpContextAccessor)
        {
            _auth = auth;
            _httpContextAccessor = httpContextAccessor;
        }

        private string GetIpAddress()
        {
            if (_httpContextAccessor.HttpContext?.Request.Headers.ContainsKey("X-Forwarded-For") == true)
            {
                return _httpContextAccessor.HttpContext.Request.Headers["X-Forwarded-For"];
            }
            return _httpContextAccessor.HttpContext?.Connection?.RemoteIpAddress?.ToString() ?? "unknown";
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            try
            {
                await _auth.RegisterAsync(dto);
                return Ok(new { message = "Registration successful" });
            }
            catch (ApplicationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            try
            {
                var ip = GetIpAddress();
                var result = await _auth.LoginAsync(dto, ip);
                return Ok(result);
            }
            catch (ApplicationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] Dictionary<string,string> body)
        {
            if (!body.TryGetValue("refreshToken", out var token))
                return BadRequest(new { message = "refreshToken required" });

            var ip = GetIpAddress();
            var result = await _auth.RefreshTokenAsync(token, ip);
            if (result == null) return Unauthorized(new { message = "Invalid token" });
            return Ok(result);
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromBody] Dictionary<string,string> body)
        {
            if (!body.TryGetValue("refreshToken", out var token))
                return BadRequest(new { message = "refreshToken required" });

            await _auth.LogoutAsync(token);
            return Ok(new { message = "Logged out" });
        }
    }
}
