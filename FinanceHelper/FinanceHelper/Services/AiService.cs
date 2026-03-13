using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using FinanceHelper.Models.Dtos;
using FinanceHelper.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Somon_TJ_Nedvisimost.Data;
using WebAPIWithJWTAndIdentity.Response;

namespace Infrastructure.Services;

public class LocalAiService : IAiService
{
    private readonly ApplicationDbContext _context;
    private readonly ITransactionService _transactionService;
    private readonly IWalletService _walletService; 
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly HttpClient _httpclient;
    private readonly string _localUrl = "http://localhost:1234/v1/chat/completions";

    public LocalAiService(
        ApplicationDbContext context,
        ITransactionService transactionService,
        IWalletService walletService,
        IServiceScopeFactory scopeFactory,
        HttpClient httpclient)
    {
        _context = context;
        _transactionService = transactionService;
        _walletService = walletService;
        _scopeFactory = scopeFactory;
        _httpclient = httpclient;
    }

   public async Task<Response<string>> GetFinancialAdviceAsync(int userId, string adviceType)
{
    // 1. Берем последние 40 транзакций для более глубокого анализа (было 30)
    var trans = await _transactionService.GetTransactionsAsync(new TransactionFilters
        { UserId = userId, PageSize = 40 });

    // 2. Получаем данные по кошелькам
    var wallets = await _walletService.GetWalletsAsync(userId);
    var totalBalance = wallets.Data?.Sum(w => w.Balance) ?? 0;
    var currency = wallets.Data?.FirstOrDefault()?.Currency.ToString() ?? "TJS";

    if (trans.Data == null || !trans.Data.Items.Any())
        return new Response<string>(HttpStatusCode.OK, "Данных для анализа пока недостаточно. Добавьте транзакции!");

    // 3. Формируем контекст (Промт)
    var sb = new StringBuilder();
    sb.AppendLine($"--- ДАННЫЕ ПОЛЬЗОВАТЕЛЯ ---");
    sb.AppendLine($"Текущий общий баланс: {totalBalance} {currency}.");
    sb.AppendLine("Последние операции:");
    
    foreach (var t in trans.Data.Items)
    {
        // Учитываем тип: 0 - Расход, 1 - Доход (проверь свои Enums!)
        string typeStr = t.Type == 0 ? "РАСХОД" : "ДОХОД";
        sb.AppendLine($"- {t.Date:dd.MM}: {t.CategoryName} ({t.Comment}) — {t.Amount} {currency} [{typeStr}]");
    }

    // 4. Логика выбора направления совета
    string taskDescription = adviceType switch
    {
        "economy" => "Сфокусируйся на расходах. Найди лишние траты и дай жесткий совет, как сэкономить в следующем месяце.",
        "profit" => "Сфокусируйся на доходах. Проанализируй источники и предложи, как можно увеличить приток денег или на чем заработать больше.",
        "invest" => "Проанализируй свободный остаток. Предложи, какую сумму можно безопасно инвестировать или отложить в финансовую подушку.",
        _ => "Проанализируй общую картину и дай краткий финансовый совет."
    };

    sb.AppendLine($"\n--- ТВОЯ ЗАДАЧА ---");
    sb.AppendLine(taskDescription);
    sb.AppendLine("Отвечай кратко (до 40 слов).");
    sb.AppendLine("Используй формат: <thinking>твой краткий анализ</thinking> твой финальный совет.");

    // 5. Вызов локальной нейронки
    var aiResponse = await CallLmStudioRaw(sb.ToString());

    if (aiResponse.success)
    {
        var parsed = ParseAiResponse(aiResponse.content);
        
        // Сохраняем инсайт в базу (используем ID последней транзакции как привязку)
        await SaveInsightAsync(trans.Data.Items.First().Id, parsed.thinking, parsed.answer);
        
        return new Response<string>(HttpStatusCode.OK, "Совет сформирован", parsed.answer);
    }

    return new Response<string>(HttpStatusCode.ServiceUnavailable, "ИИ временно недоступен: " + aiResponse.content);
}

   public async Task<Response<string>> AskAiQuestionAsync(string question, int userId)
{
    var walletsRes = await _walletService.GetWalletsAsync(userId);
    var transRes = await _transactionService.GetTransactionsAsync(new TransactionFilters 
        { UserId = userId, PageSize = 20 });

    var jsonOptions = new JsonSerializerOptions
    {
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),
        WriteIndented = true
    };

    // Формируем данные так, чтобы ИИ видел ГДЕ лежат деньги и КУДА они ушли
    var aiContext = new
    {
        wallets = walletsRes.Data?.Select(w => new { 
            w.Name, 
            Balance = w.Balance, 
            Currency = "TJS" 
        }),
        // Добавляем детализацию транзакций с комментами
        recentTransactions = transRes.Data?.Items?.Select(t => new { 
            date = t.Date.ToString("dd.MM.yyyy"), 
            category = t.CategoryName,
            comment = t.Comment, // ДОБАВИЛИ КОММЕНТ
            amount = t.Amount,
            type = t.Amount >= 0 ? "Income" : "Expense"
        })
    };

    string jsonContext = JsonSerializer.Serialize(aiContext, jsonOptions);

    var finalPrompt = $@"
        ### SYSTEM INSTRUCTIONS:
        Ты — строгий финансовый контролер. Твоя задача:
        1. Рассматривай кошельки как ОТДЕЛЬНЫЕ счета. Не складывай их в одну кучу, если тебя не просят.
        2. Внимательно читай поле 'comment' в транзакциях — там самая важная инфа.
        3. Будь реалистом: если у пользователя 27к — это не значит, что можно тратить по 8к в месяц. Напоминай о подушке безопасности.
        4. Если в транзакциях много повторов (как 'Возврат долга'), обрати на это внимание.

        ### USER DATA (JSON):
        {jsonContext}

        ### USER QUESTION:
        {question}

        ### YOUR ANALYSIS:";

    var result = await CallLmStudioRaw(finalPrompt);
    
    return new Response<string>(
        result.success ? HttpStatusCode.OK : HttpStatusCode.BadRequest, 
        result.success ? "ИИ проанализировал данные" : "Ошибка", 
        result.content
    );
}

    public async Task<Response<string>> GetBiWeeklyReportAsync(int userId)
    {
        var trans = await _transactionService.GetTransactionsAsync(new TransactionFilters
        {
            UserId = userId,
            FromDate = DateTime.UtcNow.AddDays(-15), // Используем Utc
            PageSize = 100
        });

        var wallets = await _walletService.GetWalletsAsync(userId);
        var total = wallets.Data?.Sum(w => w.Balance) ?? 0;

        if (trans.Data == null || !trans.Data.Items.Any())
            return new Response<string>(HttpStatusCode.OK, "Нет данных за 15 дней.");

        var sb = new StringBuilder($"Отчет за 15 дней. Текущий остаток: {total}.\nТранзакции:\n");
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
            var requestData = new
            {
                model = "qwen_qwen3-0.6b",
                messages = new[]
                {
                    new
                    {
                        role = "system",
                        content = @"Ты — Friday, финансовый эксперт с реальными навыками аналитики. 
Твоя задача — анализировать финансовые данные пользователя **только тогда**, когда в промте есть JSON с кошельками и транзакциями. 
Если пользователь задаёт вопросы не про финансы, доходы или расходы — **не используй JSON**, отвечай нормально, поддерживающе, как умный помощник.

Правила при анализе JSON:

1. Каждый кошелёк — отдельный счёт. Не складывай их, если не просят.
2. Доход увеличивает баланс, расход уменьшает. Считай точно.
3. Если кошелёк потерян, **он больше не участвует** в доходах/расходах и не получает бонусы.
4. Если видишь повторяющиеся транзакции, или странные «возвраты долга», отметь их, но не считай как доход/расход без проверки.
5. Всегда напоминай о подушке безопасности: нельзя тратить больше, чем разумно.
6. Не придумывай события, бонусы или доходы, которых нет в JSON.
7. Объясняй свои мысли через `<thinking>...</thinking>` и давай **чёткий практический совет** после.

Стиль ответа: дружелюбный, профессиональный, краткий, но максимально информативный."
                        
                    },
                    new { role = "user", content = promptText }
                },
                temperature = 0.3
            };

            var response = await _httpclient.PostAsJsonAsync(_localUrl, requestData);
            if (!response.IsSuccessStatusCode) return (false, "Ошибка LM Studio");

            var json = await response.Content.ReadFromJsonAsync<JsonElement>();
            var result = json.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();
            return (true, result ?? "");
        }
        catch (Exception ex)
        {
            return (false, ex.Message);
        }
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
        return ("Анализ выполнен.", rawContent);
    }

    private async Task SaveInsightAsync(int transactionId, string thinking, string answer)
    {
        using var scope = _scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var insight = new AIInsight
        {
            TransactionId = transactionId,
            ThinkingProcess = thinking,
            FinalResponse = answer,
            CreatedAt = DateTime.UtcNow // ОБЯЗАТЕЛЬНО UTC ДЛЯ POSTGRES
        };

        context.AiInsights.Add(insight);
        await context.SaveChangesAsync();
    }

    // Остальные методы (GetChatHistoryAsync, SaveMessageAsync и т.д.) без изменений, 
    // только убедись, что везде используется DateTime.UtcNow
    
    public async Task SaveMessageAsync(int sessionId, string role, string content)
    {
        var msg = new ChatMessage
        {
            ChatSessionId = sessionId,
            Role = role,
            Content = content,
            Timestamp = DateTime.UtcNow // UTC!
        };
        _context.ChatMessages.Add(msg);
        await _context.SaveChangesAsync();
    }

    public async Task<Response<ChatSessionDto>> CreateChatSessionAsync(int userId, string title)
    {
        try
        {
            var session = new ChatSession { UserId = userId, Title = title, CreatedAt = DateTime.UtcNow };
            _context.ChatSessions.Add(session);
            await _context.SaveChangesAsync();
            return new Response<ChatSessionDto>(new ChatSessionDto { Id = session.Id, Title = session.Title, CreatedAt = session.CreatedAt }) { StatusCode = 200 };
        }
        catch (Exception ex) { return new Response<ChatSessionDto>(null) { StatusCode = 500, Message = ex.Message }; }
    }

    public async Task<Response<List<ChatSessionDto>>> GetChatHistoryAsync(int userId)
    {
        var sessions = await _context.ChatSessions
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new ChatSessionDto { Id = x.Id, Title = x.Title, CreatedAt = x.CreatedAt })
            .ToListAsync();
        return new Response<List<ChatSessionDto>>(sessions) { StatusCode = 200 };
    }

    public async Task<Response<List<ChatMessageDto>>> GetChatMessagesAsync(int sessionId)
    {
        var messages = await _context.ChatMessages
            .AsNoTracking()
            .Where(x => x.ChatSessionId == sessionId)
            .OrderBy(x => x.Timestamp)
            .Select(x => new ChatMessageDto { Role = x.Role, Content = x.Content, Timestamp = x.Timestamp })
            .ToListAsync();
        return new Response<List<ChatMessageDto>>(messages) { StatusCode = 200 };
    }

    public async Task<Response<bool>> UpdateChatTitleAsync(int sessionId, string newTitle)
    {
        var session = await _context.ChatSessions.FindAsync(sessionId);
        if (session == null) return new Response<bool>(false) { StatusCode = 404 };
        session.Title = newTitle;
        await _context.SaveChangesAsync();
        return new Response<bool>(true) { StatusCode = 200 };
    }

    public async Task<Response<string>> SpeechToTextAsync(byte[] audioData)
    {
        try
        {
            using var content = new MultipartFormDataContent();
            var audioContent = new ByteArrayContent(audioData);
            audioContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("audio/wav");
            content.Add(audioContent, "file", "audio.wav");
            var response = await _httpclient.PostAsync("http://localhost:5001/whisper/asr", content);
            var result = await response.Content.ReadAsStringAsync();
            return new Response<string> { Data = result, StatusCode = 200 };
        }
        catch (Exception ex) { return new Response<string> { StatusCode = 500, Message = ex.Message }; }
    }
}