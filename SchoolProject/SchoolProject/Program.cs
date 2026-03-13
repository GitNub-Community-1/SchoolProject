using Domain.Dtos;
using FinanceHelper.Models.Entities;
using Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SchoolProject.Components;
using SchoolProject.Data;
using SchoolProject.Models.Entities;
using SchoolProject.Services;
using SchoolProject.Services.Interfaces;


var builder = WebApplication.CreateBuilder(args);

// ========== 1. РЕГИСТРАЦИЯ ВСЕХ СЕРВИСОВ ==========

// Добавляем DbContext (PostgreSQL)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Добавляем Identity
builder.Services.AddIdentity<User, IdentityRole<int>>(config =>
    {
        config.Password.RequiredLength = 4;
        config.Password.RequireDigit = false;
        config.Password.RequireNonAlphanumeric = false;
        config.Password.RequireUppercase = false;
        config.User.RequireUniqueEmail = true;
        config.Tokens.PasswordResetTokenProvider = TokenOptions.DefaultProvider;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders();

// Аутентификация и куки
builder.Services.AddAuthentication(Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "auth_ticket";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Strict;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.LoginPath = "/account/login";
    });

// Razor Components
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// HTTP клиент
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri(builder.Configuration["BaseUri"] ?? "http://localhost:5506/")
});

// ===== ТВОИ ШКОЛЬНЫЕ СЕРВИСЫ (ВСЕ В ОДНОМ МЕСТЕ) =====
builder.Services.AddScoped<IQuestionService, QuestionService>();
builder.Services.AddScoped<IAIService, AIService>();
builder.Services.AddScoped<IDateService, DateService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<INewsService, NewsService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<IEventService, EventService>(); // если есть

// CORS настройка
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:3000", "http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

// Дополнительные сервисы
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddAuthorization();
builder.Services.AddAntiforgery();
builder.Services.AddHttpContextAccessor();
builder.Services.AddMemoryCache();
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
builder.Services.AddControllers();
builder.Services.AddHttpClient();

// Email конфигурация
var emailConfig = builder.Configuration.GetSection("EmailConfiguration").Get<EmailConfiguration>();
if (emailConfig != null) builder.Services.AddSingleton(emailConfig);

// PostgreSQL настройки
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

// ========== 2. СБОРКА ПРИЛОЖЕНИЯ ==========
var app = builder.Build();

// ========== 3. ИНИЦИАЛИЗАЦИЯ БАЗОВЫХ ДАННЫХ ==========
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    
    // Добавляем типы мероприятий, если их нет
    if (!context.EventTypes.Any())
    {
        context.EventTypes.AddRange(
            new EventType { Name = "Спортивное мероприятие", Icon = "⚽", Color = "#4CAF50" },
            new EventType { Name = "Концерт", Icon = "🎵", Color = "#9C27B0" },
            new EventType { Name = "Экскурсия", Icon = "🚌", Color = "#2196F3" },
            new EventType { Name = "Олимпиада", Icon = "🏆", Color = "#FFC107" },
            new EventType { Name = "Родительское собрание", Icon = "👪", Color = "#795548" },
            new EventType { Name = "Мастер-класс", Icon = "🎨", Color = "#E91E63" },
            new EventType { Name = "Лекция", Icon = "📚", Color = "#607D8B" },
            new EventType { Name = "Праздник", Icon = "🎉", Color = "#FF5722" }
        );
        context.SaveChanges();
    }
    
    // Инициализация AI документа (если нужно)
    try
    {
        var aiService = scope.ServiceProvider.GetRequiredService<IAIService>();
        // Здесь можно вызвать метод загрузки документа, если он есть
        // await aiService.LoadSchoolDocumentAsync();
    }
    catch { }
}

// ========== 4. НАСТРОЙКА MIDDLEWARE ==========
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseCors("AllowFrontend");
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapControllers(); // Добавляем маппинг контроллеров

app.Run();