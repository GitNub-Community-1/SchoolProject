using FinanceHelper.Models.Dtos;
using WebAPIWithJWTAndIdentity.Response;

namespace Infrastructure.Services;

public interface IWalletService
{
    Task<Response<List<WalletSummaryDto>>> GetWalletsAsync(int userId);
    Task<Response<WalletSummaryDto>> GetWalletByIdAsync(int id);
    Task<Response<WalletSummaryDto>> AddWalletAsync(WalletCreateDto walletDto, int userId);
    Task<Response<WalletSummaryDto>> UpdateWalletAsync(WalletSummaryDto walletDto);
    Task<Response<string>> DeleteWalletAsync(int id);
    Task<Response<bool>> UpdateBalanceAsync(int walletId, decimal amount);
}