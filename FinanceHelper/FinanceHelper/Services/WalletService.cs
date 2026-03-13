using System.Net;
using AutoMapper;
using FinanceHelper.Models.Dtos;
using FinanceHelper.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Somon_TJ_Nedvisimost.Data;
using WebAPIWithJWTAndIdentity.Response;

namespace Infrastructure.Services;

public class WalletService(ApplicationDbContext context, IMapper mapper, IMemoryCache memoryCache) : IWalletService
{
    public async Task<Response<List<WalletSummaryDto>>> GetWalletsAsync(int userId)
    {
        string cacheKey = $"wallet_list_user_{userId}";

        if (memoryCache.TryGetValue(cacheKey, out Response<List<WalletSummaryDto>>? cachedResponse))
        {
            return cachedResponse!;
        }

        var wallets = await context.Wallets
            .Where(w => w.UserId == userId)
            .ToListAsync();

        var result = mapper.Map<List<WalletSummaryDto>>(wallets);
        var response = new Response<List<WalletSummaryDto>>(HttpStatusCode.OK, "Wallets retrieved", result);

        memoryCache.Set(cacheKey, response, TimeSpan.FromMinutes(10));
        return response;
    }
    
    public async Task<Response<WalletSummaryDto>> GetWalletByIdAsync(int id)
    {
        string cacheKey = $"wallet_{id}";

        if (memoryCache.TryGetValue(cacheKey, out Response<WalletSummaryDto>? cachedResponse))
        {
            return cachedResponse!;
        }

        var wallet = await context.Wallets.FindAsync(id);
        if (wallet == null)
            return new Response<WalletSummaryDto>(HttpStatusCode.NotFound, "Wallet not found");

        var result = mapper.Map<WalletSummaryDto>(wallet);
        var response = new Response<WalletSummaryDto>(HttpStatusCode.OK, "Success", result);

        memoryCache.Set(cacheKey, response, TimeSpan.FromMinutes(5));
        return response;
    }

    public async Task<Response<WalletSummaryDto>> AddWalletAsync(WalletCreateDto walletDto, int userId)
    {
        var wallet = mapper.Map<Wallet>(walletDto);
        wallet.UserId = userId;

        context.Wallets.Add(wallet);
        await context.SaveChangesAsync();

        memoryCache.Remove($"wallet_list_user_{userId}");

        return new Response<WalletSummaryDto>(HttpStatusCode.Created, "Created", mapper.Map<WalletSummaryDto>(wallet));
    }
    
    public async Task<Response<WalletSummaryDto>> UpdateWalletAsync(WalletSummaryDto walletDto)
    {
        var wallet = await context.Wallets.FindAsync(walletDto.Id);
        if (wallet == null)
            return new Response<WalletSummaryDto>(HttpStatusCode.NotFound, "Not found");

        wallet.Name = walletDto.Name;
        wallet.Currency = walletDto.Currency;

        await context.SaveChangesAsync();

        memoryCache.Remove($"wallet_list_user_{wallet.UserId}");
        memoryCache.Remove($"wallet_{wallet.Id}");

        return new Response<WalletSummaryDto>(HttpStatusCode.OK, "Updated", mapper.Map<WalletSummaryDto>(wallet));
    }
    
    public async Task<Response<string>> DeleteWalletAsync(int id)
    {
        var wallet = await context.Wallets.FindAsync(id);
        if (wallet == null)
            return new Response<string>(HttpStatusCode.NotFound, "Not found");

        context.Wallets.Remove(wallet);
        await context.SaveChangesAsync();

        memoryCache.Remove($"wallet_list_user_{wallet.UserId}");
        memoryCache.Remove($"wallet_{id}");

        return new Response<string>(HttpStatusCode.OK, "Deleted");
    }
    
    public async Task<Response<bool>> UpdateBalanceAsync(int walletId, decimal amount)
    {
        var wallet = await context.Wallets.FindAsync(walletId);
        if (wallet == null) return new Response<bool>(HttpStatusCode.NotFound, "Not found", false);

        wallet.Balance += amount;

        await context.SaveChangesAsync();
        memoryCache.Remove($"wallet_list_user_{wallet.UserId}");
        memoryCache.Remove($"wallet_{walletId}");

        return new Response<bool>(HttpStatusCode.OK, "Balance sync", true);
    }
}