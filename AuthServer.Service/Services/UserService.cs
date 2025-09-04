using AuthServer.Core.Dtos;
using AuthServer.Core.Entities;
using AuthServer.Core.Services;
using AuthServer.Service.AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using SharedLibrary.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthServer.Service.Services
{
    public class UserService(UserManager<UserApp> _userManager,RoleManager<IdentityRole> _roleManager) : IUserService
    {
        public async Task<Response<UserAppDto>> CreateUserAsync(CreateUserDto createUserDto)
        {
            var user = new UserApp {Email = createUserDto.Email,UserName = createUserDto.UserName };

            var result = await _userManager.CreateAsync(user,createUserDto.Password);

            if(!result.Succeeded)
            {
                var errors = result.Errors.Select(x=>x.Description).ToList();

                return Response<UserAppDto>.Fail(new ErrorDto(errors,true),400);
            }

            return Response<UserAppDto>.Success(ObjectMapper.Mapper.Map<UserAppDto>(user),200);
        }

        public async Task<Response<NoContent>> CreateUserRoleAsync(CreateUserRoleDto createUserRoleDto)
        {
            // Kullanıcıyı bul
            var user = await _userManager.FindByEmailAsync(createUserRoleDto.Email);
            if (user == null)
                return Response<NoContent>.Fail("Email Not Found", 404, true);

            // Rol yoksa oluştur
            if (!await _roleManager.RoleExistsAsync(createUserRoleDto.Role))
                await _roleManager.CreateAsync(new IdentityRole(createUserRoleDto.Role));

            // Kullanıcıya rol ata
            await _userManager.AddToRoleAsync(user, createUserRoleDto.Role);

            return Response<NoContent>.Success(StatusCodes.Status201Created);
        }


        public async Task<Response<UserAppDto>> GetUserByUserNameAsync(string userName)
        {
            var user = await _userManager.FindByNameAsync(userName);

            if (user == null)
            {
                return Response<UserAppDto>.Fail("UserName not found", 404, true);
            }

            return Response<UserAppDto>.Success(ObjectMapper.Mapper.Map<UserAppDto>(user), 200);
        }
    }
}
