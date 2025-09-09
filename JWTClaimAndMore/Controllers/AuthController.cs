using JWTClaimAndMore.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JWTClaimAndMore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IConfiguration _config;

        //inject via program.cs
        public AuthController(AppDbContext db, IConfiguration config)
        {
            _db = db;
            _config = config;
        }
        //[HttpPost("login")]
        //public IActionResult Login([FromBody] LoginDto loginDto)
        //{

        //}
        
    }
}
