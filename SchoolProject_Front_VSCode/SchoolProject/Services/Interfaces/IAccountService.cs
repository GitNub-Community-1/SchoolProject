using _002.AuthenticationWithMvc.Dtos;
using Domain.Dtos;
using FinanceHelper.Models.Entities;
using WebAPIWithJWTAndIdentity.Response;

namespace FinanceHelper.Services;

public interface IAccountService
{
    Task<Response<LoginResponseDto>> LoginAsync(LoginDto loginDto);
    Task<Response<RegisterDto>> RegisterAsync(RegisterDto model);
    Task<Response<string>> ChangePasswordAsync(ChangePasswordModel model, string userId);
    Task<User> GetCurrentUserAsync();
    public Task<Response<bool>> UpdateProfileAsync(User model);
    Task<Response<string>> ForgotPasswordAsync(string email);
    Task<Response<string>> ResetPasswordAsync(ResetPasswordDto model);
}