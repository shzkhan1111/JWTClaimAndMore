using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using JWTClaimAndMore.DTO;
using JWTClaimAndMore.Models;
using JWTClaimAndMore.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace JWTClaimAndMore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IJwtService _jwtService;

        //inject via program.cs
        public AuthController(IJwtService jwtService)
        {
            _jwtService = jwtService;
        }
        [HttpPost]
        public IActionResult Login([FromBody] LoginDto request)
        {
            if (request.UserName == "abcperson" && request.Password == "password123")
            {
                var roles = new List<string> { "Admin" };
                var token = _jwtService.GenerateToken(request.UserName, roles);
                return Ok(new { token });
            }

            return Unauthorized("Invalid credentials");
        }
    }
}
