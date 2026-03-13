using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text;
using Domain.Dtos;
using FinanceHelper.Models.Dtos;
using FinanceHelper.Models.Entities;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using MimeKit.Text;
using Somon_TJ_Nedvisimost.Data;
using WebAPIWithJWTAndIdentity.Response;

namespace Infrastructure.Services;

public class AccountService(
    IEmailService _emailService,
    RoleManager<IdentityRole<int>> _roleManager,
    ApplicationDbContext _context,
    IConfiguration _configuration,
    UserManager<User> _userManager) : IAccountService
{
    public async Task<Response<RegisterDto>> Register(RegisterDto model)
    {
        var mapped = new User
        {
            Fullname = $"{model.FirstName} {model.LastName}",
            UserName = model.Username,
            Email = model.Email,
            PhoneNumber = model.PhoneNumber
        };

        var response = await _userManager.CreateAsync(mapped, model.Password);

        if (response.Succeeded)
        {
            await _userManager.AddToRoleAsync(mapped, "User");
            return new Response<RegisterDto>(HttpStatusCode.OK, "The user registered successfully!", model);
        }
        
        var errors = string.Join(", ", response.Errors.Select(e => e.Description));
        return new Response<RegisterDto>(HttpStatusCode.BadRequest, $"Регистрация не удалась: {errors}");
    }

    public async Task<Response<string>> Login(LoginDto login, HttpContext httpContext, bool rememberMe = false)
    {
        var user = await _userManager.FindByNameAsync(login.Username);
        if (user == null) return new Response<string>(HttpStatusCode.BadRequest, "Login or password incorrect");

        var checkPassword = await _userManager.CheckPasswordAsync(user, login.Password);
        if (!checkPassword) return new Response<string>(HttpStatusCode.BadRequest, "Login or password incorrect");

        // ПРОВЕРКА 2FA
        if (await _userManager.GetTwoFactorEnabledAsync(user))
        {
            var token = await _userManager.GenerateTwoFactorTokenAsync(user, "Email");
            
            _emailService.SendEmail(new MessageDto(
                new[] { user.Email! }, 
                "FinanceHelper: Код безопасности", 
                $"<h1>Ваш код 2FA: <span style='color:blue'>{token}</span></h1>"), TextFormat.Html);

            return new Response<string>(HttpStatusCode.Accepted, "Two-factor code sent. Please verify.");
        }

        return await CompleteLogin(user, httpContext, rememberMe);
    }

    // МЕТОД ПОДТВЕРЖДЕНИЯ КОДА (ВЫЗЫВАЕТСЯ ПОСЛЕ LOGIN)
    public async Task<Response<string>> VerifyTwoFactor(Verify2FaDto model, HttpContext httpContext)
    {
        var user = await _userManager.FindByNameAsync(model.Username);
        if (user == null) return new Response<string>(HttpStatusCode.BadRequest, "User not found");

        var isValid = await _userManager.VerifyTwoFactorTokenAsync(user, "Email", model.Code);
        if (!isValid) return new Response<string>(HttpStatusCode.BadRequest, "Invalid security code");

        return await CompleteLogin(user, httpContext, false);
    }

    private async Task<Response<string>> CompleteLogin(User user, HttpContext httpContext, bool rememberMe = false)
    {
        var token = await GenerateJwtToken(user, rememberMe);

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.UserName!),
            new Claim(ClaimTypes.Email, user.Email!),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim("jwt", token) 
        };

        var roles = await _userManager.GetRolesAsync(user);
        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

        var authProperties = new AuthenticationProperties
        {
            IsPersistent = rememberMe, 
            ExpiresUtc = rememberMe 
                ? DateTimeOffset.UtcNow.AddMinutes(15)  // 15 минут если Remember me
                : DateTimeOffset.UtcNow.AddHours(10)    // 10 часов если нет
        };
        
        await httpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(claimsIdentity),
            authProperties);

        return new Response<string>(HttpStatusCode.OK, "Login successful!");
    }

    private async Task<string> GenerateJwtToken(User user, bool rememberMe = false)
    {
        var key = Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!);
        var securityKey = new SymmetricSecurityKey(key);
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
        
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Name, user.UserName!),
            new(JwtRegisteredClaimNames.Email, user.Email!),
            new(JwtRegisteredClaimNames.NameId, user.Id.ToString())
        };

        var roles = await _userManager.GetRolesAsync(user);
        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

        var expiryTime = rememberMe 
            ? DateTime.UtcNow.AddMinutes(15)   // 15 минут если Remember me
            : DateTime.UtcNow.AddHours(10);   // 10 часов если нет

        var token = new JwtSecurityToken(
            _configuration["Jwt:Issuer"],
            _configuration["Jwt:Audience"],
            claims,
            expires: expiryTime,
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    // МЕТОД ДЛЯ ВКЛЮЧЕНИЯ/ОТКЛЮЧЕНИЯ 2FA (ДЛЯ ПРОФИЛЯ)
    public async Task<Response<string>> ToggleTwoFactor(string userId, bool enabled)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return new Response<string>(HttpStatusCode.NotFound, "User not found");

        await _userManager.SetTwoFactorEnabledAsync(user, enabled);
        
        if (enabled)
        {
            return new Response<string>(HttpStatusCode.OK, "Two-factor authentication enabled successfully");
        }
        else
        {
            return new Response<string>(HttpStatusCode.OK, "Two-factor authentication disabled successfully");
        }
    }

    public async Task<Response<string>> ChangePassword(ChangePasswordDto passwordDto, string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        var checkPassword = await _userManager.CheckPasswordAsync(user!, passwordDto.OldPassword);
        if (!checkPassword) return new Response<string>(HttpStatusCode.BadRequest, "password is incorrect");
        
        var token = await _userManager.GeneratePasswordResetTokenAsync(user!);
        var result = await _userManager.ResetPasswordAsync(user!, token, passwordDto.Password);
        return result.Succeeded 
            ? new Response<string>(HttpStatusCode.OK, "success") 
            : new Response<string>(HttpStatusCode.BadRequest, "could not reset password");
    }

    public async Task<Response<string>> ForgotPasswordTokenGenerator(ForgotPasswordDto forgotPasswordDto)
    {
        var existing = await _userManager.FindByEmailAsync(forgotPasswordDto.Email);
        if (existing == null) return new Response<string>(HttpStatusCode.BadRequest, "not found");
        
        var token = await _userManager.GeneratePasswordResetTokenAsync(existing);
        _emailService.SendEmail(
            new MessageDto(new[] { forgotPasswordDto.Email }, "Reset Password",
                $"<h1>Your token:</h1><p>{token}</p>"),
            TextFormat.Html);

        return new Response<string>(HttpStatusCode.OK, "Reset link sent to email");
    }

    public async Task<Response<string>> ResetPassword(ResetPasswordDto resetPasswordDto)
    {
        var user = await _userManager.FindByEmailAsync(resetPasswordDto.Email);
        if (user == null) return new Response<string>(HttpStatusCode.BadRequest, "user not found");

        var result = await _userManager.ResetPasswordAsync(user, resetPasswordDto.Token, resetPasswordDto.Password);
        return result.Succeeded 
            ? new Response<string>(HttpStatusCode.OK, "success") 
            : new Response<string>(HttpStatusCode.BadRequest, "please try again");
    }

    public async Task<Response<string>> AddOrRemoveUserFromRole(UserRoleDto userRole, bool delete = false)
    {
        var role = await _roleManager.FindByIdAsync(userRole.RoleId);
        var user = await _userManager.FindByIdAsync(userRole.UserId);
        if (user == null || role == null) return new Response<string>(HttpStatusCode.NotFound, "Not found");

        if (delete)
        {
            await _userManager.RemoveFromRoleAsync(user, role.Name!);
            return new Response<string>(HttpStatusCode.OK, "removed");
        }

        if (await _userManager.IsInRoleAsync(user, role.Name!)) 
            return new Response<string>(HttpStatusCode.BadRequest, "Role already exists");

        await _userManager.AddToRoleAsync(user, role.Name!);
        return new Response<string>(HttpStatusCode.OK, "done");
    }
}