using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using JWTClaimAndMore.Services.Interface;
using Microsoft.IdentityModel.Tokens;

namespace JWTClaimAndMore.Services
{
    public class JwtService : IJwtService
    {
        private readonly string _secret;
        public JwtService(IConfiguration configuration)
        {
            _secret = configuration["Jwt:Key"] ?? throw new Exception("JWT Key not configured");
        }
        public string GenerateToken(string username, List<string> roles)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name , username)
            };
            //add roles to claim
            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));
            //get key from appsetting and encode it
            var k = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secret));
            var creds = new SigningCredentials(k, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: creds
                );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
