using FinanceHelper.Models.Entities;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Somon_TJ_Nedvisimost.Data;

namespace Infrastructure.BackgroundServices;

public class MonthlyReportWorker(IServiceProvider serviceProvider, ILogger<MonthlyReportWorker> logger) 
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
{
    logger.LogInformation("Воркер финансовой аналитики запущен.");

    while (!stoppingToken.IsCancellationRequested)
    {
        List<int> userIds;
        using (var scope = serviceProvider.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            userIds = await db.Users.Select(u => u.Id).ToListAsync(stoppingToken);
        }

        foreach (var userId in userIds)
        {
            try 
            {
                using (var scope = serviceProvider.CreateScope())
                {
                    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                    var aiService = scope.ServiceProvider.GetRequiredService<IAiService>();

                    var lastReport = await db.Reports
                        .Where(r => r.UserId == userId)
                        .OrderByDescending(r => r.CreatedAt)
                        .FirstOrDefaultAsync(stoppingToken);

                    if (lastReport != null && (DateTime.Now - lastReport.CreatedAt).TotalDays < 15)
                    {
                        continue;
                    }

                    logger.LogInformation($"Генерация отчета для UserID {userId}...");
                    
                    var aiResponse = await aiService.GetBiWeeklyReportAsync(userId);

                    if (aiResponse.StatusCode == 200 && !string.IsNullOrEmpty(aiResponse.Data))
                    {
                        var newReport = new FinancialReport
                        {
                            UserId = userId,
                            Content = aiResponse.Data,
                            CreatedAt = DateTime.Now
                        };

                        db.Reports.Add(newReport);
                        await db.SaveChangesAsync(stoppingToken);
                        logger.LogInformation($"Отчет для UserID {userId} сохранен.");
                    }
                }
                
                await Task.Delay(5000, stoppingToken);
            }
            catch (Exception ex)
            {
                logger.LogError($"Ошибка при обработке юзера {userId}: {ex.Message}");
            }
        }

        logger.LogInformation("Цикл проверки завершен. Сон 6 часов.");
        await Task.Delay(TimeSpan.FromHours(6), stoppingToken);
    }
}
}