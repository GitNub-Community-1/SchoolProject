using FinanceHelper.Models.Dtos;
using WebAPIWithJWTAndIdentity.Response;

namespace FinanceHelper.Services.Interfaces;

public interface IStatisticsService
{
    Task<Response<FinancialStatsDto>> GetGeneralStatsAsync(int userId, int month, int year);
}