using AuthServer.Core.Dtos;
using AuthServer.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;


namespace AuthServer.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController(IUserService _userService) : CustomBaseController
    {
        [HttpPost("CreateUser")]
        public async Task<IActionResult> CreateUser(CreateUserDto createUserDto) => ActionResultInstance(await _userService.CreateUserAsync(createUserDto));

        [Authorize]
        [HttpGet("GetUser")]
        public async Task<IActionResult> GetUser() => ActionResultInstance(await _userService.GetUserByUserNameAsync(HttpContext.User.Identity.Name));

        [Authorize]
        [HttpPost("CreateUserRole")]
        public async Task<IActionResult> CreateUserRole(CreateUserRoleDto createUserRoleDto) => ActionResultInstance(await _userService.CreateUserRoleAsync(createUserRoleDto));
    }
}
