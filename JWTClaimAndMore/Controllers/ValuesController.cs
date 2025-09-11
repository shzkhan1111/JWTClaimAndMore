using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JWTClaimAndMore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {
        [HttpGet("public")]
        public IActionResult Public() => Ok("This is public");

        [Authorize]
        [HttpGet("protected")]
        public IActionResult Protected() => Ok("You are authenticated");

        [Authorize(Roles = "Admin")]
        [HttpGet("admin")]
        public IActionResult Admin() => Ok("You are an Admin!");
    }
}
