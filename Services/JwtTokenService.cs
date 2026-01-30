using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace UserManagementAPI.Services
{
    public class JwtTokenService
    {
        private readonly string _key;
        private readonly string _issuer;
        private readonly string _audience;
        public JwtTokenService(IConfiguration config)
        {
            _key = config["Jwt:Key"] ?? "supersecretkey1234567890";
            _issuer = config["Jwt:Issuer"] ?? "UserManagementAPI";
            _audience = config["Jwt:Audience"] ?? "UserManagementAPIClient";
        }

        public string GenerateToken(string username, TimeSpan? lifetime = null)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, username)
            };
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_key));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expires = DateTime.UtcNow.Add(lifetime ?? TimeSpan.FromHours(8));
            var token = new JwtSecurityToken(
                issuer: _issuer,
                audience: _audience,
                claims: claims,
                expires: expires,
                signingCredentials: creds
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public void RevokeToken(string token)
        {
            // Aquí puedes implementar la lógica real de revocación si lo necesitas.
            // Por ahora, este método es solo un placeholder.
        }
    }
}