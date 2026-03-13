using System.Net;
using System.Security.Claims;
using _002.AuthenticationWithMvc.Dtos;
using Domain.Dtos;
using FinanceHelper.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebAPIWithJWTAndIdentity.Response;

namespace _002.AuthenticationWithMvc.Services;

public class AccountService(UserManager<User> userManager, SignInManager<User> signInManager) : IAccountService
{
    public async Task<Response<LoginResponseDto>> LoginAsync(LoginDto loginDto)
    {
        var user = await userManager.FindByNameAsync(loginDto.Username);
        if (user is not null)
        {
            var isValidPassword = await userManager.CheckPasswordAsync(user, loginDto.Password);
            if (isValidPassword)
            {
                var claims = new List<Claim>()
                {
                    new (ClaimTypes.Name, user.UserName!),
                    new (ClaimTypes.Email, user.Email!),
                    new ("FullName", user.Fullname)
                };
                
                await signInManager.SignInWithClaimsAsync(user, true, claims);
                return new Response<LoginResponseDto>(new LoginResponseDto()
                {
                    User =user,
                    Claims = claims
                });
            }
            else
            {
                return new Response<LoginResponseDto>(HttpStatusCode.BadRequest, "password is incorrect");
            }
        }
        return new Response<LoginResponseDto>(HttpStatusCode.BadRequest, "login or password is incorrect");
    }
    
    public async Task<Response<RegisterDto>> RegisterAsync(RegisterDto model)
    {
        var mapped = new User
        {
            Fullname = $"{model.FirstName} {model.LastName}",
            UserName = model.Username,
            Email = model.Email,
            PhoneNumber = model.PhoneNumber
        };
        var response = await userManager.CreateAsync(mapped,model.Password);
        if (response.Succeeded)
            return new Response<RegisterDto>(HttpStatusCode.OK,"Registered Succefully!",model);
        else return new Response<RegisterDto>(HttpStatusCode.BadRequest, response.Errors.Select(e=>e.Description).ToList());
    }
    public async Task<Response<string>> ChangePasswordAsync(ChangePasswordModel model,string userId)
    { 
        
        var user = await userManager.FindByIdAsync(userId);
        if (string.IsNullOrEmpty(userId))
            return new Response<string>("Пользователь не авторизован") ;
        
        var result = await userManager.ChangePasswordAsync(user, model.OldPassword, model.NewPassword);

        if (result.Succeeded)
        {
            await signInManager.RefreshSignInAsync(user);
            return new Response<string>(HttpStatusCode.OK,"Пароль успешно изменён");
        }
        else if(model.NewPassword != model.ConfirmPassword)
            return new Response<string>(HttpStatusCode.BadRequest,"Ошибка! Пароли не совпадают");
        else 
            return new Response<string>(HttpStatusCode.BadRequest,"Ошибка! Пароль не изменён");
    }
}