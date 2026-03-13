using FinanceHelper.Services.Interfaces;
using Infrastructure.Services;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Polling;
using System.Threading;
using Microsoft.EntityFrameworkCore;
namespace FinanceHelper.Services;

public class TelegramIntegrationService(IAiService aiService, IServiceProvider serviceProvider) : ITelegramIntegrationService
{
    // public async Task HandleUpdateAsync(ITelegramBotClient bot, Update update, CancellationToken cancellationToken)
    // {
    //
    //     if (update.Message is not { Text: { } messageText }) return;
    //     
    //     int userId = 1; 
    //
    //     var response = await ((OnlineAiService)aiService).ProcessTelegramMessageAsync(userId, messageText);
    //     
    //     await bot.SendMessage(
    //         chatId: update.Message.Chat.Id, 
    //         text: response, 
    //         cancellationToken: cancellationToken
    //     );
    // }
    
}

public interface IAiService
{
}