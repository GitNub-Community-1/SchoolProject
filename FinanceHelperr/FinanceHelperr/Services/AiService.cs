using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using FinanceHelper.Models.Dtos;
using FinanceHelper.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Somon_TJ_Nedvisimost.Data;
using WebAPIWithJWTAndIdentity.Response;

namespace Infrastructure.Services;

public class LocalAiService(
    ITransactionService transactionService, 
    IServiceScopeFactory scopeFactory) : IAiService
{
    private readonly string _localUrl = "http://localhost:1234/v1/chat/completions";

    public async Task<Response<string>> GetFinancialAdviceAsync(int userId)
    {
        var trans = await transactionService.GetTransactionsAsync(new TransactionFilters { UserId = userId, PageSize = 5 });
        
        if (trans.Data == null || !trans.Data.Items.Any())
            return new Response<string>(HttpStatusCode.OK, "Данных пока нет.");

        var prompt = "Проанализируй мои последние траты и дай совет по экономии. " +
                     "Обязательно начни ответ с тега <thinking> и опиши свои рассуждения, " +
                     "а затем напиши финальный совет. Траты: " + 
                     string.Join(", ", trans.Data.Items.Select(t => $"{t.CategoryName}: {t.Amount}"));
        
        var aiResponse = await CallLmStudioRaw(prompt);

        if (aiResponse.success)
        {
            var parsed = ParseAiResponse(aiResponse.content);
            
            await SaveInsightAsync(trans.Data.Items.First().Id, parsed.thinking, parsed.answer);

            return new Response<string>(HttpStatusCode.OK, "Совет получен", parsed.answer);
        }

        return new Response<string>(HttpStatusCode.ServiceUnavailable, aiResponse.content);
    }

    public async Task<Response<string>> AskAiQuestionAsync(string question, int userId)
    {
        var result = await CallLmStudioRaw(question);
        return new Response<string>(result.success ? HttpStatusCode.OK : HttpStatusCode.BadRequest, "ИИ ответил", result.content);
    }

    public async Task<Response<string>> GetBiWeeklyReportAsync(int userId)
    {
        var trans = await transactionService.GetTransactionsAsync(new TransactionFilters 
        { 
            UserId = userId, 
            FromDate = DateTime.Now.AddDays(-15), 
            PageSize = 50 
        });

        if (trans.Data == null || !trans.Data.Items.Any())
            return new Response<string>(HttpStatusCode.OK, "Нет данных за 15 дней.");

        var sb = new StringBuilder("Сделай финансовый отчет за 15 дней. Используй структуру <thinking>мысли</thinking> ответ:\n");
        foreach (var t in trans.Data.Items)
            sb.AppendLine($"- {t.CategoryName}: {t.Amount} ({(t.Type == 0 ? "Расход" : "Доход")})");

        var aiResponse = await CallLmStudioRaw(sb.ToString());
        
        if (aiResponse.success)
        {
            var parsed = ParseAiResponse(aiResponse.content);
            await SaveInsightAsync(trans.Data.Items.First().Id, parsed.thinking, parsed.answer);
            return new Response<string>(HttpStatusCode.OK, "Отчет готов", parsed.answer);
        }

        return new Response<string>(HttpStatusCode.InternalServerError, "Ошибка ИИ");
    }
    private async Task<(bool success, string content)> CallLmStudioRaw(string promptText)
    {
        try
        {
            using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(120) };
            var requestData = new
            {
                model = "local-model",
                messages = new[] 
                { 
                    new { role = "system", content = "Ты финансовый эксперт. Всегда используй тег <thinking> для рассуждений." },
                    new { role = "user", content = promptText } 
                },
                temperature = 0.7
            };

            var response = await client.PostAsJsonAsync(_localUrl, requestData);
            if (!response.IsSuccessStatusCode) return (false, "LM Studio Error");

            var json = await response.Content.ReadFromJsonAsync<JsonElement>();
            var result = json.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();
            return (true, result ?? "");
        }
        catch (Exception ex) { return (false, ex.Message); }
    }

    private (string thinking, string answer) ParseAiResponse(string rawContent)
    {
        if (rawContent.Contains("<thinking>") && rawContent.Contains("</thinking>"))
        {
            var start = rawContent.IndexOf("<thinking>") + 10;
            var end = rawContent.IndexOf("</thinking>");
            var thinking = rawContent.Substring(start, end - start);
            var answer = rawContent.Substring(end + 11);
            return (thinking.Trim(), answer.Trim());
        }
        return ("Модель не предоставила рассуждений.", rawContent);
    }

    private async Task SaveInsightAsync(int transactionId, string thinking, string answer)
    {
        using var scope = scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var insight = new AIInsight
        {
            TransactionId = transactionId,
            ThinkingProcess = thinking,
            FinalResponse = answer,
            CreatedAt = DateTime.Now
        };
        
        context.AiInsights.Add(insight);
        await context.SaveChangesAsync();
    }
}