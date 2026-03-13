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
            using (var scope = serviceProvider.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var aiService = scope.ServiceProvider.GetRequiredService<IAiService>();

                // 1. Берем всех юзеров
                var users = await db.Users.ToListAsync(stoppingToken);

                foreach (var user in users)
                {
                    // 2. ПРОВЕРКА: Есть ли отчет, которому меньше 15 дней?
                    var lastReport = await db.Reports
                        .Where(r => r.UserId == user.Id)
                        .OrderByDescending(r => r.CreatedAt)
                        .FirstOrDefaultAsync(stoppingToken);

                    if (lastReport != null && (DateTime.Now - lastReport.CreatedAt).TotalDays < 15)
                    {
                        logger.LogInformation($"Юзер {user.UserName}: Отчет еще свежий. Пропускаем.");
                        continue;
                    }

                    // 3. Если отчета нет или он старый — вызываем ИИ
                    logger.LogInformation($"Генерация отчета для {user.UserName} через LM Studio...");
                    
                    var aiResponse = await aiService.GetBiWeeklyReportAsync(user.Id);

                    if (aiResponse.StatusCode == 200 && !string.IsNullOrEmpty(aiResponse.Data))
                    {
                        var newReport = new FinancialReport
                        {
                            UserId = user.Id,
                            Content = aiResponse.Data,
                            CreatedAt = DateTime.Now
                        };

                        db.Reports.Add(newReport);
                        await db.SaveChangesAsync(stoppingToken);
                        
                        logger.LogInformation($"Отчет для {user.UserName} успешно сохранен.");
                    }

                    // 4. Пауза между юзерами, чтобы 3050 не сгорела (5 секунд)
                    await Task.Delay(5000, stoppingToken);
                }
            }

            // Проверяем базу раз в 6 часов (чтобы не гонять проц зря)
            logger.LogInformation("Цикл проверки завершен. Воркер засыпает на 6 часов.");
            await Task.Delay(TimeSpan.FromHours(6), stoppingToken);
        }
    }
}