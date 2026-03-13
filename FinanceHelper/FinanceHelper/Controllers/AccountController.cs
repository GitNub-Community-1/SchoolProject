using System.Net;
using Microsoft.AspNetCore.Mvc;
using _002.AuthenticationWithMvc.Dtos;
using _002.AuthenticationWithMvc.Services;
using Domain.Dtos;
using FinanceHelper.Models.Entities;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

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
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordModel model)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        var result = await accountService.ChangePasswordAsync(model, userId);
        if(result.StatusCode == 200)
            return Ok(new {HttpStatusCode.OK, message = "Пароль успешно изменен" });
        else
            return BadRequest(result.Message);
    }
}