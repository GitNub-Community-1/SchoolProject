using FinanceHelper.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Somon_TJ_Nedvisimost.Data;

// Наследуемся от IdentityDbContext и указываем типы: <Юзер, Роль, ТипКлюча>
public class ApplicationDbContext : IdentityDbContext<User, IdentityRole<int>, int>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Category> Categories { get; set; }
    public DbSet<Transaction> Transactions { get; set; }
    // DbSet<User> писать НЕ НУЖНО, он уже есть внутри IdentityDbContext под именем Users
    public DbSet<Wallet> Wallets { get; set; }
    public DbSet<AIInsight> AiInsights { get; set; }
    public DbSet<FinancialReport> Reports { get; set; }
    public DbSet<ChatSession> ChatSessions { get; set; }
    public DbSet<ChatMessage> ChatMessages { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        // ОБЯЗАТЕЛЬНО вызываем базовый метод, чтобы настроить таблицы Identity
        base.OnModelCreating(builder);

        // Здесь можно добавить свои настройки связей, если нужно
    }
}