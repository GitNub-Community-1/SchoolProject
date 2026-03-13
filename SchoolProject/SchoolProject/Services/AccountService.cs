using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using _002.AuthenticationWithMvc.Dtos;
using Domain.Dtos;

using FinanceHelper.Models.Entities;
using Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SchoolProject.Data;
using WebAPIWithJWTAndIdentity.Response;

 namespace FinanceHelper.Services;


public class AccountService : IAccountService
{
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IEmailService _emailService;
    private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly string _apiKey;



    public AccountService(
        UserManager<User> userManager, 
        SignInManager<User> signInManager, 
        IHttpContextAccessor httpContextAccessor, 
        IEmailService emailService,
        IDbContextFactory<ApplicationDbContext> contextFactory,
        HttpClient httpClient,
        IConfiguration configuration) 
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _httpContextAccessor = httpContextAccessor;
        _emailService = emailService;
        _contextFactory = contextFactory;
        _httpClient = httpClient;
    
        _configuration = configuration; 
        _apiKey = _configuration["GroqToken"] ?? ""; 
    }

    public async Task<Response<RegisterDto>> RegisterAsync(RegisterDto model)
    {
        var mapped = new User
        {
            Fullname = $"{model.FirstName} {model.LastName}",
            UserName = model.Username,
            Email = model.Email,
            PhoneNumber = model.PhoneNumber,

            TelegramUsername = model.TelegramUsername?.Replace("@", "").Trim()
        };

        var response = await _userManager.CreateAsync(mapped, model.Password);
        
        return response.Succeeded 
            ? new Response<RegisterDto>(HttpStatusCode.OK, "Регистрация успешна!", model)
            : new Response<RegisterDto>(HttpStatusCode.BadRequest, response.Errors.Select(e => e.Description).ToList());
    }

    

    public async Task<Response<LoginResponseDto>> LoginAsync(LoginDto loginDto)
    {
        var user = await _userManager.FindByNameAsync(loginDto.Username);
        if (user != null && await _userManager.CheckPasswordAsync(user, loginDto.Password))
        {
            var claims = new List<Claim> {
                new(ClaimTypes.Name, user.UserName!),
                new(ClaimTypes.Email, user.Email!),
                new("FullName", user.Fullname),
                new(ClaimTypes.NameIdentifier, user.Id.ToString())
            };
            await _signInManager.SignInWithClaimsAsync(user, true, claims);
            return new Response<LoginResponseDto>(new LoginResponseDto { User = user, Claims = claims });
        }
        return new Response<LoginResponseDto>(HttpStatusCode.BadRequest, "Логин или пароль неверны");
    }

    public async Task<User> GetCurrentUserAsync()
    {
        var userPrincipal = _httpContextAccessor.HttpContext?.User;
        return userPrincipal == null ? null : await _userManager.GetUserAsync(userPrincipal);
    }

    public async Task<Response<bool>> UpdateProfileAsync(User model)
    {
        var user = await _userManager.FindByIdAsync(model.Id.ToString());
        if (user == null) return new Response<bool>(HttpStatusCode.NotFound, "Юзер не найден");

        user.Fullname = model.Fullname;
        user.Email = model.Email;
        user.UserName = model.UserName;
        user.TelegramUsername = model.TelegramUsername?.Replace("@", "").Trim();

        var result = await _userManager.UpdateAsync(user);
        if (result.Succeeded)
        {
            await _signInManager.RefreshSignInAsync(user);
            return new Response<bool>(HttpStatusCode.OK, "Обновлено", true);
        }
        return new Response<bool>(HttpStatusCode.BadRequest, "Ошибка обновления");
    }

    public async Task<Response<string>> ChangePasswordAsync(ChangePasswordModel model, string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return new Response<string>(HttpStatusCode.NotFound, "Юзер не найден");

        var result = await _userManager.ChangePasswordAsync(user, model.OldPassword, model.NewPassword);
        if (result.Succeeded)
        {
            await _signInManager.RefreshSignInAsync(user);
            return new Response<string>(HttpStatusCode.OK, "Пароль изменен");
        }
        return new Response<string>(HttpStatusCode.BadRequest, "Ошибка смены пароля");
    }

    public async Task<Response<string>> ForgotPasswordAsync(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null) return new Response<string>(HttpStatusCode.BadRequest, "Email не найден");

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var encodedToken = Microsoft.AspNetCore.WebUtilities.WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
        var callbackUrl = $"https://localhost:5506/reset-password?email={user.Email}&token={encodedToken}";

        _emailService.SendEmail(new MessageDto(new[] { user.Email! }, "Сброс пароля", callbackUrl), MimeKit.Text.TextFormat.Html);
        return new Response<string>(HttpStatusCode.OK, "Письмо отправлено");
    }

    public async Task<Response<string>> ResetPasswordAsync(ResetPasswordDto model)
    {
        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user == null) return new Response<string>(HttpStatusCode.BadRequest, "Юзер не найден");

        var result = await _userManager.ResetPasswordAsync(user, model.Token, model.Password);
        return result.Succeeded 
            ? new Response<string>(HttpStatusCode.OK, "Готово") 
            : new Response<string>(HttpStatusCode.BadRequest, "Ошибка сброса");
    }
}