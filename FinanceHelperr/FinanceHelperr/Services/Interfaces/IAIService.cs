using FinanceHelper.Models.Dtos;
using WebAPIWithJWTAndIdentity.Response;

namespace Infrastructure.Services;

public interface IAiService
{
    
    Task<Response<string>> GetFinancialAdviceAsync(int userId);
    
    Task<Response<string>> AskAiQuestionAsync(string question, int userId);
    
    Task<Response<string>> GetBiWeeklyReportAsync(int userId);
}