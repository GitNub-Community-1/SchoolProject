using System.Text;
using _002.AuthenticationWithMvc.Services;
using Domain.Dtos;
using FinanceHelper.Components;
using FinanceHelper.Models.Entities;
using FinanceHelper.Services;
using FinanceHelper.Services.Interfaces;
using Infrastructure.Services;
using Infrastructure.BackgroundServices;
using Infrastructure.Seed;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Somon_TJ_Nedvisimost.Data;
using Microsoft.AspNetCore.Http;
Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;
var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.SetMinimumLevel(LogLevel.Debug); // Ставим Debug, чтобы видеть SQL и Auth
// --- 1. БАЗА ДАННЫХ ---
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// --- 2. IDENTITY & AUTHENTICATION ---
builder.Services.AddIdentity<User, IdentityRole<int>>(config =>
    {
        config.Password.RequiredLength = 4;
        config.Password.RequireDigit = false;
        config.Password.RequireNonAlphanumeric = false;
        config.Password.RequireUppercase = false;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddSignInManager() 
    .AddDefaultTokenProviders();

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
builder.Services.AddAuthentication(Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "auth_ticket";
        options.Cookie.HttpOnly = true; // Твоя защита от кражи через JS (F12)
        options.Cookie.SameSite = SameSiteMode.Strict;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.LoginPath = "/account/login"; // Куда кидать, если не авторизован
    });
// --- 3. BLAZOR CORE SERVICES (ПОРЯДОК ВАЖЕН) ---
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddScoped(sp =>
{
    // HttpClient, который работает через SignalR / Blazor Browser
    return new HttpClient
    {
        BaseAddress = new Uri(builder.Configuration["BaseUri"] ?? "http://localhost:5130/")
    };
});

builder.Services.AddCascadingAuthenticationState(); 
builder.Services.AddAuthorization(); 
builder.Services.AddAntiforgery();
builder.Services.AddHttpContextAccessor();

// --- 4. ОСТАЛЬНЫЕ СЕРВИСЫ ---
builder.Services.AddMemoryCache(); 
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies()); 
builder.Services.AddControllers(); 
builder.Services.AddHttpClient();

// Твои кастомные сервисы
builder.Services.AddScoped<ThemeService>();
var emailConfig = builder.Configuration.GetSection("EmailConfiguration").Get<EmailConfiguration>();
builder.Services.AddSingleton(emailConfig!);
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<Seeder>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IWalletService, WalletService>();
builder.Services.AddScoped<ITransactionService, TransactionService>();
builder.Services.AddScoped<IAiService, LocalAiService>();
builder.Services.AddScoped<IStatisticsService, StatisticsService>();
builder.Services.AddHostedService<MonthlyReportWorker>();

var app = builder.Build();

// --- 5. ИНИЦИАЛИЗАЦИЯ БАЗЫ ---
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        var seeder = services.GetRequiredService<Seeder>();
        await context.Database.MigrateAsync();
        await seeder.SeedRole();
        await seeder.SeedUser();
        Console.WriteLine("--> База готова, роли и админ на месте!");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"--> Ошибка при старте: {ex.Message}");
    }
}
// Создаем scope для получения сервисов
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        // 1. Применяем миграции автоматически (чтобы не писать database update вручную)
        await context.Database.MigrateAsync();
        // 2. Заполняем базу категориями
        await DbInitializer.SeedSystemCategories(context);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Ошибка при инициализации базы данных");
    }
}
// --- 6. MIDDLEWARE (ПОРЯДОК СТРОГИЙ!) ---
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting(); 

app.UseAuthentication(); // 1. Кто ты?
app.UseAuthorization();  // 2. Что тебе можно?
app.UseAntiforgery();    // 3. Защита форм (после Auth, чтобы знать юзера)
app.MapControllers();
app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();