using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MiniApp1.API.Controllers
{
    [Authorize(Policy = "AgePolicy")]
    [Authorize(Roles ="Admin",Policy = "CityPolicy")]
    [Route("api/[controller]")]
    [ApiController]
    public class StocksController : ControllerBase
    {
        [HttpGet("GetStock")]
        public IActionResult GetStock()
        {
            var userName = HttpContext.User.Identity.Name;
            var userIdClaim = User.Claims.FirstOrDefault(x=>x.Type == ClaimTypes.NameIdentifier);

            //veritabanindan userid veya username alanlari uzerinden gerekli datalari cek

            return Ok($"UserName: {userName} - UserId {userIdClaim.Value}");
        }
    }
}
