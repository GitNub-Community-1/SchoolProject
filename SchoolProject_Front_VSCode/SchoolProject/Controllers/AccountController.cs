using System.Net;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using _002.AuthenticationWithMvc.Dtos;
using Domain.Dtos;
using FinanceHelper.Models.Entities;
using FinanceHelper.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FinanceHelper.Controllers;

[Route("account")]
public class AccountController(IAccountService accountService) : ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromForm] LoginDto loginDto)
    {
        var response = await accountService.LoginAsync(loginDto);
            return LocalRedirect("/"); 
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromForm] RegisterDto registerDto)
    {
        var response = await accountService.RegisterAsync(registerDto);
            return Redirect("/login?message=Registration successful! Please login.");
    }

    [HttpGet("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationDefaults.AuthenticationScheme);
        Response.Cookies.Delete(".AspNetCore.Identity.Application", new CookieOptions 
        { 
            Path = "/",
        });

        return Redirect("/");
    }
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordModel model, [FromQuery] string? userId)
    {
        Console.WriteLine("!!! КОНТРОЛЛЕР ПОЛУЧИЛ ЗАПРОС !!!===========================================================================================================================");
    
        if (!ModelState.IsValid) 
        {
            Console.WriteLine("!!! ОШИБКА МОДЕЛИ !!!");
            foreach (var modelState in ModelState)
            {
                foreach (var error in modelState.Value.Errors)
                {
                    Console.WriteLine($"Поле: {modelState.Key}, Ошибка: {error.ErrorMessage}");
                }
            }
            return BadRequest(ModelState);
        }
        
        Console.WriteLine($"!!! ID ЮЗЕРА: {userId} !!!"); 

        var result = await accountService.ChangePasswordAsync(model, userId);
        if(result.StatusCode == 200)
            return Ok(new {HttpStatusCode.OK, message = "Пароль успешно изменен" });
        else
            return BadRequest(result.Message);
    }
    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto model)
    {
        if (string.IsNullOrEmpty(model.Email))
            return BadRequest("Email обязателен");

        var result = await accountService.ForgotPasswordAsync(model.Email);
        
        if (result.StatusCode == (int) HttpStatusCode.OK)
            return Ok(new { message = "Инструкции по сбросу отправлены на почту" });
            
        return BadRequest(result.Message);
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto model)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await accountService.ResetPasswordAsync(model);

        if (result.StatusCode == (int) HttpStatusCode.OK)
            return Ok(new { message = "Пароль успешно изменен" });

        return BadRequest(result.Message);
    }
}

