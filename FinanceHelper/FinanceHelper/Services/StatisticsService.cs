using AutoMapper;
using FinanceHelper.Models.Dtos;
using FinanceHelper.Models.Enums;
using FinanceHelper.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Somon_TJ_Nedvisimost.Data;
using WebAPIWithJWTAndIdentity.Response;

namespace FinanceHelper.Services;

public class StatisticsService(ApplicationDbContext context, IMapper mapper) : IStatisticsService
{
    public async Task<Response<FinancialStatsDto>> GetGeneralStatsAsync(int userId, int month, int year)
    {
        var currentStart = new DateTime(year, month, 1).ToUniversalTime();
        var currentEnd = currentStart.AddMonths(1).AddDays(-1);
        
        var lastStart = currentStart.AddMonths(-1);
        var lastEnd = currentStart.AddDays(-1);

        // 1. Считаем текущий месяц
        var currentTrans = await context.Transactions
            .Where(t => t.UserId == userId && t.Timestamp >= currentStart && t.Timestamp <= currentEnd)
            .ToListAsync();

        // 2. Считаем прошлый месяц для разницы
        var lastTrans = await context.Transactions
            .Where(t => t.UserId == userId && t.Timestamp >= lastStart && t.Timestamp <= lastEnd)
            .ToListAsync();

        var stats = new FinancialStatsDto
        {
            TotalIncome = currentTrans.Where(t => t.Type == CategoryType.Income).Sum(t => t.Amount),
            TotalExpense = currentTrans.Where(t => t.Type == CategoryType.Expense).Sum(t => t.Amount),
            
            TopExpenses = mapper.Map<List<TransactionDto>>(
                currentTrans.Where(t => t.Type == CategoryType.Expense)
                .OrderByDescending(t => t.Amount).Take(5)),
            
            TopIncomes = mapper.Map<List<TransactionDto>>(
                currentTrans.Where(t => t.Type == CategoryType.Income)
                .OrderByDescending(t => t.Amount).Take(5))
        };
        
        decimal lastExpense = lastTrans.Where(t => t.Type == CategoryType.Expense).Sum(t => t.Amount);
        stats.ExpenseDiffPercent = lastExpense == 0 ? 0 : ((stats.TotalExpense - lastExpense) / lastExpense) * 100;

        return new Response<FinancialStatsDto> { Data = stats, StatusCode = 200 };
    }
}