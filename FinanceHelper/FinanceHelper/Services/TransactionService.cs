using System.Net;
using AutoMapper;
using FinanceHelper.Models.Dtos;
using FinanceHelper.Models.Entities;
using FinanceHelper.Models.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Somon_TJ_Nedvisimost.Data;
using WebAPIWithJWTAndIdentity.Response;

namespace Infrastructure.Services;

public class TransactionService(
    ApplicationDbContext context, 
    IMapper mapper, 
    IMemoryCache memoryCache,
    IWalletService walletService) : ITransactionService
{
    public async Task<Response<PagedResult<TransactionDto>>> GetTransactionsAsync(TransactionFilters filters)
{
    string cacheKey = $"trans_user_{filters.UserId}_p{filters.PageNumber}_s{filters.PageSize}_f{filters.FromDate}_t{filters.ToDate}";

    // 1. Пытаемся взять из кэша
    if (memoryCache.TryGetValue(cacheKey, out Response<PagedResult<TransactionDto>>? cachedResponse))
    {
        return cachedResponse!;
    }

    var query = context.Transactions
        .AsNoTracking() // Улучшает производительность и отключает отслеживание
        .Include(t => t.Category)
        .Include(t => t.Wallet)
        .Where(t => t.UserId == filters.UserId);

    if (filters.FromDate.HasValue) 
    {
        var fromDateUtc = DateTime.SpecifyKind(filters.FromDate.Value, DateTimeKind.Utc);
        query = query.Where(t => t.Timestamp >= fromDateUtc);
    }

    if (filters.ToDate.HasValue) 
    {
        var toDateUtc = DateTime.SpecifyKind(filters.ToDate.Value, DateTimeKind.Utc);
        query = query.Where(t => t.Timestamp <= toDateUtc);
    }
    
    if (filters.WalletId.HasValue) query = query.Where(t => t.WalletId == filters.WalletId.Value);
    if (filters.CategoryId.HasValue) query = query.Where(t => t.CategoryId == filters.CategoryId.Value);
    if (filters.Type.HasValue) query = query.Where(t => t.Type == filters.Type.Value);
    
    var totalCount = await query.CountAsync();

    var transactions = await query
        .OrderByDescending(t => t.Timestamp)
        .Skip((filters.PageNumber - 1) * filters.PageSize)
        .Take(filters.PageSize)
        .ToListAsync();

    // МАГИЯ ТУТ: Маппим в DTO СРАЗУ. DTO — это простые классы, они не "умирают" после закрытия DbContext
    var dtos = mapper.Map<List<TransactionDto>>(transactions);

    var result = new PagedResult<TransactionDto>
    {
        Items = dtos,
        TotalCount = totalCount,
        PageNumber = filters.PageNumber,
        PageSize = filters.PageSize
    };

    var response = new Response<PagedResult<TransactionDto>>(HttpStatusCode.OK, "Success", result);

    // Кэшируем уже готовый результат с DTO
    memoryCache.Set(cacheKey, response, TimeSpan.FromMinutes(2));
    return response;
}

    public async Task<Response<TransactionDto>> AddTransactionAsync(TransactionCreateDto dto, int userId)
    {

        var category = await context.Categories.FindAsync(dto.CategoryId);
        if (category == null) return new Response<TransactionDto>(HttpStatusCode.NotFound, "Category not found");

  
        var transaction = mapper.Map<Transaction>(dto);
        transaction.UserId = userId;
        transaction.Type = category.Type; 

        decimal updateAmount = transaction.Type == CategoryType.Expense ? -dto.Amount : dto.Amount;
        var balanceResult = await walletService.UpdateBalanceAsync(dto.WalletId, updateAmount);

        if (balanceResult.StatusCode != (int)HttpStatusCode.OK)
            return new Response<TransactionDto>(HttpStatusCode.BadRequest, "Error updating wallet balance");


        context.Transactions.Add(transaction);
        await context.SaveChangesAsync();


        ClearUserCache(userId);

        var resultDto = mapper.Map<TransactionDto>(transaction);
        return new Response<TransactionDto>(HttpStatusCode.OK, "Transaction added", resultDto);
    }

    public async Task<Response<string>> DeleteTransactionAsync(int id)
    {
        var transaction = await context.Transactions.FindAsync(id);
        if (transaction == null) return new Response<string>(HttpStatusCode.NotFound, "Not found");

      
        decimal returnAmount = transaction.Type == CategoryType.Expense ? transaction.Amount : -transaction.Amount;
        await walletService.UpdateBalanceAsync(transaction.WalletId, returnAmount);

        context.Transactions.Remove(transaction);
        await context.SaveChangesAsync();

        ClearUserCache(transaction.UserId);

        return new Response<string>(HttpStatusCode.OK, "Transaction deleted and balance restored");
    }

    public async Task<Response<TransactionDto>> GetTransactionByIdAsync(int id)
    {
        var transaction = await context.Transactions
            .Include(t => t.Category)
            .Include(t => t.Wallet)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (transaction == null) return new Response<TransactionDto>(HttpStatusCode.NotFound, "Not found");

        return new Response<TransactionDto>(HttpStatusCode.OK, "Success", mapper.Map<TransactionDto>(transaction));
    }

    public async Task<Response<TransactionDto>> UpdateTransactionAsync(TransactionDto dto)
    {

        var oldTransaction = await context.Transactions
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == dto.Id);

        if (oldTransaction == null) 
            return new Response<TransactionDto>(HttpStatusCode.NotFound, "Транзакция не найдена");

        decimal rollbackAmount = oldTransaction.Type == CategoryType.Expense 
            ? oldTransaction.Amount 
            : -oldTransaction.Amount;
    
        await walletService.UpdateBalanceAsync(oldTransaction.WalletId, rollbackAmount);
        var newCategory = await context.Categories.FindAsync(dto.CategoryId);
        if (newCategory == null) return new Response<TransactionDto>(HttpStatusCode.NotFound, "Категория не найдена");

        decimal applyAmount = newCategory.Type == CategoryType.Expense 
            ? -dto.Amount 
            : dto.Amount;

        var balanceResult = await walletService.UpdateBalanceAsync(dto.WalletId, applyAmount);
        if (balanceResult.StatusCode != (int)HttpStatusCode.OK)
            return new Response<TransactionDto>(HttpStatusCode.BadRequest, "Ошибка обновления нового баланса");
        
        var transaction = mapper.Map<Transaction>(dto);
        transaction.Type = newCategory.Type; 

        context.Transactions.Update(transaction);
        await context.SaveChangesAsync();
        ClearUserCache(transaction.UserId);

        return new Response<TransactionDto>(HttpStatusCode.OK, "Обновлено успешно", mapper.Map<TransactionDto>(transaction));
    }
    private void ClearUserCache(int userId)
    {
        memoryCache.Remove($"wallet_list_user_{userId}");
    }
}