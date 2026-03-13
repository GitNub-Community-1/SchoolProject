using Domain.Dtos;
using FinanceHelper.Models.Entities;
using FinanceHelper.Services;
using Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MudBlazor.Services;
using SchoolProject.Components;
using SchoolProject.Data;
using SchoolProject.Services;
using SchoolProject.Services.Interfaces;
using Test_RAG_System.Services;
using Test_RAG_System.Services.Interfaces;
using Microsoft.Extensions.Options;
using SchoolProject.Models.Entities;
using Microsoft.OpenApi.Models;  // ← ДЛЯ СВАГГЕРА

var builder = WebApplication.CreateBuilder(args);

// ===== 1. БАЗА =====
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")),
    ServiceLifetime.Scoped);

builder.Services.AddDbContextFactory<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")),
    ServiceLifetime.Scoped);

// ===== 2. IDENTITY =====
builder.Services.AddIdentity<User, IdentityRole<int>>(config =>
    {
        config.Password.RequiredLength = 4;
        config.Password.RequireDigit = false;
        config.Password.RequireNonAlphanumeric = false;
        config.Password.RequireUppercase = false;
        config.User.RequireUniqueEmail = true;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// ===== 3. АУТЕНТИФИКАЦИЯ =====
builder.Services.AddAuthentication(Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "auth_ticket";
        options.LoginPath = "/account/login";
    });

// ===== 4. БАЗОВЫЕ СЕРВИСЫ =====
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddMudServices();
builder.Services.AddLocalization();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddAuthorization();
builder.Services.AddAntiforgery();
builder.Services.AddHttpContextAccessor();
builder.Services.AddMemoryCache();
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
builder.Services.AddControllers();
builder.Services.AddHttpClient();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:3000", "http://localhost:5173")
            .AllowAnyHeader().AllowAnyMethod().AllowCredentials();
    });
});

// ===== 5. SWAGGER (ДОБАВЛЕНО!) =====
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "School Project API",
        Version = "v1",
        Description = "API для школьного проекта с AI, платежами и мероприятиями",
        Contact = new OpenApiContact
        {
            Name = "School Project",
            Email = "admin@school.ru"
        }
    });
    
    // Добавляем поддержку JWT (если используешь)
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Введите 'Bearer' [пробел] и ваш токен"
    });
    
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

// ===== 6. EMAIL КОНФИГУРАЦИЯ =====
builder.Services.Configure<EmailConfiguration>(builder.Configuration.GetSection("EmailConfiguration"));
builder.Services.AddSingleton(sp => sp.GetRequiredService<IOptions<EmailConfiguration>>().Value);

// ===== 7. RAG СЕРВИСЫ =====
builder.Services.AddScoped<IGroqAPIService>(sp => 
    new GroqAPIService(builder.Configuration["GroqToken"] ?? throw new Exception("GroqToken not found")));

builder.Services.AddScoped<IEmbeddingService>(sp => 
    new EmbeddingService(
        builder.Configuration["HuggingFace:ApiKey"] ?? throw new Exception("HuggingFace ApiKey not found"),
        builder.Configuration["HuggingFace:EmbeddingModel"] ?? "BAAI/bge-base-en-v1.5"
    ));

builder.Services.AddScoped<EmbeddingService>(sp => 
    new EmbeddingService(
        builder.Configuration["HuggingFace:ApiKey"] ?? throw new Exception("HuggingFace ApiKey not found"),
        builder.Configuration["HuggingFace:EmbeddingModel"] ?? "BAAI/bge-base-en-v1.5"
    ));

builder.Services.AddScoped<IChunkService, ChunkService>();

// ===== 8. ШКОЛЬНЫЕ СЕРВИСЫ =====
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<IQuestionService, QuestionService>();
builder.Services.AddScoped<IAIService, AIService>();
builder.Services.AddScoped<IDateService, DateService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<INewsService, NewsService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IEventService, EventService>();
builder.Services.AddScoped<ITelegramIntegrationService, TelegramService>();
builder.Services.AddScoped<IPromtAndDocumentService, PromtAndDocumentService>();

// ===== 9. СБОРКА =====
var app = builder.Build();

// ===== 10. SWAGGER UI (ДОБАВЛЕНО!) =====
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => 
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "School Project API V1");
        c.RoutePrefix = "swagger";  // Доступно по адресу /swagger
        c.DocumentTitle = "School API Documentation";
    });
}

// ===== 11. БАЗА ДАННЫХ =====
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    context.Database.Migrate(); // создаём таблицы
    
    // Заполняем типы мероприятий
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
}

// ===== 12. MIDDLEWARE =====
app.UseHttpsRedirection();
app.UseRouting();
app.UseCors("AllowFrontend");
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.MapControllers();

app.Run();