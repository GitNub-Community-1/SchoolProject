using System.Text;
using Domain.Dtos;
using FinanceHelper.Components;
using FinanceHelper.Models.Entities;
using FinanceHelper.Services;
using Infrastructure.Services;
using Infrastructure.BackgroundServices; // Папка, где лежит твой воркер
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Somon_TJ_Nedvisimost.Data;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// --- 1. БАЗА ДАННЫХ (PostgreSQL / Npgsql) ---
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
// --- 2. IDENTITY (Настройка пользователей) ---
builder.Services.AddIdentity<User, IdentityRole<int>>(options =>
    {
        options.Password.RequireDigit = false;
        options.Password.RequiredLength = 6;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequireUppercase = false;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders(); 

// --- 3. JWT АУТЕНТИФИКАЦИЯ ---
var jwtSettings = builder.Configuration.GetSection("Jwt");
var key = Encoding.UTF8.GetBytes(jwtSettings["Key"]!);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ClockSkew = TimeSpan.Zero
    };
});

// --- 4. РЕГИСТРАЦИЯ СЕРВИСОВ (Dependency Injection) ---

// Инструменты
builder.Services.AddMemoryCache(); // Для пагинации и кэша
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies()); 
builder.Services.AddControllers(); 
builder.Services.AddRazorComponents().AddInteractiveServerComponents();

// Сервис темы
builder.Services.AddScoped<ThemeService>();

// Твои бизнес-сервисы
var emailConfig = builder.Configuration.GetSection("EmailConfiguration").Get<EmailConfiguration>();
builder.Services.AddSingleton(emailConfig!);
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IAccountService, AccountService>();

// Сервисы финансов и ИИ
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IWalletService, WalletService>();
builder.Services.AddScoped<ITransactionService, TransactionService>();
builder.Services.AddScoped<IAiService, LocalAiService>(); // Тот самый под LM Studio

// --- 5. ФОНОВЫЕ ЗАДАЧИ (WORKERS) ---
// Этот парень будет просыпаться и мучить твою 3050 по расписанию
builder.Services.AddHostedService<MonthlyReportWorker>();

// --- ПОСТРОЕНИЕ ПРИЛОЖЕНИЯ ---
var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        
        // 1. Проверяет наличие базы и создает её, если её нет
        // 2. Накатывает все миграции, которых еще нет в БД
        if (context.Database.GetPendingMigrations().Any())
        {
            await context.Database.MigrateAsync();
            Console.WriteLine("--> Миграции успешно применены!");
        }
        else
        {
            Console.WriteLine("--> База данных актуальна, миграции не требуются.");
        }
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Ошибка при создании или миграции базы данных!");
    }
}
// --------------------------
// --- 6. MIDDLEWARE (Пайплайн обработки запросов) ---
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.UseAuthentication(); // Сначала КТО ты
app.UseAuthorization();  // Потом ЧТО тебе можно

// Маппинг API и Blazor
app.MapControllers(); 
// app.MapRazorComponents<>()
//     .AddInteractiveServerRenderMode();

app.Run();