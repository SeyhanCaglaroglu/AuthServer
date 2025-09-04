using AuthServer.Core.Dtos;
using AuthServer.Core.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuthServer.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuthenticationService _authenticationService) : CustomBaseController
    {
        [HttpPost("CreateToken")]
        public async Task<IActionResult> CreateToken(LoginDto loginDto) => ActionResultInstance(await _authenticationService.CreateToken(loginDto));


        [HttpPost("CreateClientToken")]
        public IActionResult CreateClientToken(ClientLoginDto clientLoginDto) => ActionResultInstance(_authenticationService.CreateClientToken(clientLoginDto));


        [HttpPost("CreateTokenByRefreshToken")]
        public async Task<IActionResult> CreateTokenByRefreshToken(RefreshTokenDto refreshTokenDto) => ActionResultInstance(await _authenticationService.CreateTokenByRefreshToken(refreshTokenDto.Token));


        [HttpPost("RevokeRefreshToken")]
        public async Task<IActionResult> RevokeRefreshToken(RefreshTokenDto refreshTokenDto) => ActionResultInstance(await _authenticationService.RevokeRefreshToken(refreshTokenDto.Token));
    }
}
