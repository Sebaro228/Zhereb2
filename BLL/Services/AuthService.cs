using AutoMapper;
using BLL.DTOs;
using BLL.Interfaces;
using DLL.Repositories;
using Domain.Roles;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zhereb2.Models;

namespace BLL.Services
{
    public class AuthService(IJwtService service, RefreshTokenRepository refreshTokenRepository, UserManager<User> userManager, SignInManager<User> signInManager, IMapper mapper) : IAuthService
    {
        public async Task<(bool success, string message, AuthResponse? response)> LoginAsync(LoginRequest login)
        {
            var user = await userManager.FindByNameAsync(login.UserName);
            if (user == null) return (false, "User not found", null);
            var res = await signInManager.PasswordSignInAsync(user, login.Password, true, false);
            if (!res.Succeeded) return (false, "Invalid password", null);
            var responce = await GetAuthResponceAsync(user);
            return (true, "Success", responce);
        }
        public async Task<(bool success, string message, AuthResponse? response)> RefreshTokenAsync(string token)
        {
            var refreshTokenEntity = await refreshTokenRepository.GetRefreshAsync(token);
            if (refreshTokenEntity == null || refreshTokenEntity.IsExpired || !refreshTokenEntity.IsActive)
            {
                return (false, "Invalid refresh token", null);
            }
            refreshTokenEntity.isRevoked = true;
            await refreshTokenRepository.UpdateAsync(refreshTokenEntity, refreshTokenEntity.Id);
            var user = await userManager.FindByIdAsync(refreshTokenEntity.UserId);
            if (user == null) return (false, "User not found", null);
            var response = await GetAuthResponceAsync(user);
            return (true, "Token refreshed successfully", response);
        }
        public async Task<(bool success, string message)> RegisterAsync(RegisterRequest register)
        {
            var user = await userManager.FindByNameAsync(register.UserName);
            if (user != null) return (false, "User is already exist");
            user = await userManager.FindByEmailAsync(register.Email);
            if (user != null) return (false, "User is already exist");
            user = mapper.Map<User>(register);
            user.EmailConfirmed = true;
            var res = await userManager.CreateAsync(user, register.Password);
            if (!res.Succeeded)
            {
                var errors = res.Errors.Select(x => x.Description);
                return (false, string.Join('\n', errors));
            }
            await userManager.AddToRoleAsync(user, Roles.User);
            return (true, "Success");
        }
        async Task<AuthResponse> GetAuthResponceAsync(User user)
        {
            var jwttoken = await service.GetJwt(user);
            var refreshToken = service.GetRefresh(user);

            var refreshTokenEntity = new RefreshToken
            {
                UserId = user.Id,
                Token = refreshToken,
                Expired = DateTime.UtcNow.AddDays(30),
                Created = DateTime.UtcNow
            };

            await refreshTokenRepository.CreateAsync(refreshTokenEntity);

            return new AuthResponse
            {
                UserName = user.UserName,
                Email = user.Email,
                AccessToken = jwttoken,
                RefreshToken = refreshToken,
                Expiration = DateTime.UtcNow.AddMinutes(15),
                Roles = (await userManager.GetRolesAsync(user)).ToList()
            };
        }
    }
}
