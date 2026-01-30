using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using UserManagementAPI.Models.Dtos;
using Microsoft.Extensions.Configuration;
using UserManagementAPI.Services;

namespace UserManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly JwtTokenService _jwtService;
        private readonly ILogger<AuthController> _logger;
        private readonly IConfiguration _config;

        public AuthController(JwtTokenService jwtService, ILogger<AuthController> logger, IConfiguration config)
        {
            _jwtService = jwtService;
            _logger = logger;
            _config = config;
        }

        // POST: api/auth/token
        // For demo purposes accepts any username/password and returns a token
        [HttpPost("token")]
        [AllowAnonymous]
        public ActionResult<object> Token([FromBody] AuthRequestDto request)
        {
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
                return BadRequest("username and password required");

            // Aquí deberías validar usuario/contraseña contra una base de datos real
            var token = _jwtService.GenerateToken(request.Username, TimeSpan.FromHours(8));
            _logger.LogInformation("Issued JWT for user {Username}", request.Username);
            return Ok(new { token, expiresIn = 8 * 60 * 60 });
        }

        // POST: api/auth/revoke
        [HttpPost("revoke")]
        public IActionResult Revoke([FromBody] string token)
        {
            if (string.IsNullOrWhiteSpace(token)) return BadRequest();
            _jwtService.RevokeToken(token);
            return NoContent();
        }
    }
}