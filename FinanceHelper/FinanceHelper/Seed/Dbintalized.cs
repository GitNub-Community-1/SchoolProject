using FinanceHelper.Models.Entities; // Замени на свои неймспейсы
using FinanceHelper.Models.Enums;
using Somon_TJ_Nedvisimost.Data; // Твой контекст из логов

public static class DbInitializer
{
    public static async Task SeedSystemCategories(ApplicationDbContext context)
    {
        // Если категории уже есть, ничего не делаем
        if (context.Categories.Any(c => c.IsSystem)) return;

        var systemCategories = new List<Category>
        {
            // РАСХОДЫ (10 штук)
            new() { Name = "Продукты", Icon = "bi-cart", ColorHex = "#FF5733", Type = CategoryType.Expense, IsSystem = true },
            new() { Name = "Транспорт", Icon = "bi-bus-front", ColorHex = "#3498DB", Type = CategoryType.Expense, IsSystem = true },
            new() { Name = "Жилье", Icon = "bi-house", ColorHex = "#9B59B6", Type = CategoryType.Expense, IsSystem = true },
            new() { Name = "Здоровье", Icon = "bi-heart-pulse", ColorHex = "#E74C3C", Type = CategoryType.Expense, IsSystem = true },
            new() { Name = "Развлечения", Icon = "bi-controller", ColorHex = "#F1C40F", Type = CategoryType.Expense, IsSystem = true },
            new() { Name = "Связь/IT", Icon = "bi-wifi", ColorHex = "#16A085", Type = CategoryType.Expense, IsSystem = true },
            new() { Name = "Одежда", Icon = "bi-bag-check", ColorHex = "#E67E22", Type = CategoryType.Expense, IsSystem = true },
            new() { Name = "Кафе/Рестораны", Icon = "bi-cup-hot", ColorHex = "#D35400", Type = CategoryType.Expense, IsSystem = true },
            new() { Name = "Подарки", Icon = "bi-gift", ColorHex = "#FF69B4", Type = CategoryType.Expense, IsSystem = true },
            new() { Name = "Другое", Icon = "bi-three-dots", ColorHex = "#7F8C8D", Type = CategoryType.Expense, IsSystem = true },

            // ДОХОДЫ (10 штук)
            new() { Name = "Зарплата", Icon = "bi-cash-stack", ColorHex = "#2ECC71", Type = CategoryType.Income, IsSystem = true },
            new() { Name = "Фриланс", Icon = "bi-laptop", ColorHex = "#27AE60", Type = CategoryType.Income, IsSystem = true },
            new() { Name = "Подарки", Icon = "bi-box2-heart", ColorHex = "#FD79A8", Type = CategoryType.Income, IsSystem = true },
            new() { Name = "Дивиденды", Icon = "bi-graph-up-arrow", ColorHex = "#00CEC9", Type = CategoryType.Income, IsSystem = true },
            new() { Name = "Продажа вещей", Icon = "bi-tags", ColorHex = "#6C5CE7", Type = CategoryType.Income, IsSystem = true },
            new() { Name = "Кэшбэк", Icon = "bi-arrow-return-left", ColorHex = "#F0932B", Type = CategoryType.Income, IsSystem = true },
            new() { Name = "Проценты", Icon = "bi-percent", ColorHex = "#E17055", Type = CategoryType.Income, IsSystem = true },
            new() { Name = "Премия", Icon = "bi-trophy", ColorHex = "#F1C40F", Type = CategoryType.Income, IsSystem = true },
            new() { Name = "Аренда", Icon = "bi-key", ColorHex = "#0984E3", Type = CategoryType.Income, IsSystem = true },
            new() { Name = "Возврат долга", Icon = "bi-person-check", ColorHex = "#B2BEC3", Type = CategoryType.Income, IsSystem = true }
        };

        await context.Categories.AddRangeAsync(systemCategories);
        await context.SaveChangesAsync();
    }
}