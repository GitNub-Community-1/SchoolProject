using _002.AuthenticationWithMvc.Dtos;
using Domain.Dtos;
using FinanceHelper.Models.Entities;
using WebAPIWithJWTAndIdentity.Response;

namespace _002.AuthenticationWithMvc.Services;

public interface IAccountService
{
    Task<Response<LoginResponseDto>> LoginAsync(LoginDto loginDto);
    Task<Response<RegisterDto>> RegisterAsync(RegisterDto model);
    public Task<Response<string>> ChangePasswordAsync(ChangePasswordModel model, string userId);
}