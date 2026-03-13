using Domain.Dtos;
using FinanceHelper.Models.Dtos;
using WebAPIWithJWTAndIdentity.Response;

namespace Infrastructure.Services;

public interface IAccountService
{
    Task<Response<RegisterDto>> Register(RegisterDto model);
    Task<Response<string>> Login(LoginDto login, HttpContext httpContext, bool rememberMe = false);
    Task<Response<string>> VerifyTwoFactor(Verify2FaDto model, HttpContext httpContext);
    Task<Response<string>> ToggleTwoFactor(string userId, bool enabled);
    Task<Response<string>> AddOrRemoveUserFromRole(UserRoleDto userRole, bool delete = false);
    Task<Response<string>> ResetPassword(ResetPasswordDto resetPasswordDto);
    Task<Response<string>> ForgotPasswordTokenGenerator(ForgotPasswordDto forgotPasswordDto);
    Task<Response<string>> ChangePassword(ChangePasswordDto passwordDto, string userId);
}