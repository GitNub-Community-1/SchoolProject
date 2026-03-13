# 📊 FinanceHelper - Полная Документация Проекта

**Дата документирования:** 28 января 2026  
**Версия .NET:** 9.0  
**БД:** PostgreSQL  
**Фреймворк UI:** Blazor Server Components  

---

## 📑 Оглавление
1. [Обзор проекта](#обзор-проекта)
2. [Архитектура проекта](#архитектура-проекта)
3. [Структура файлов](#структура-файлов)
4. [Модели данных (Entities)](#модели-данных-entities)
5. [DTO классы](#dto-классы)
6. [Перечисления (Enums)](#перечисления-enums)
7. [Сервисы](#сервисы)
8. [Контроллеры](#контроллеры)
9. [UI компоненты (Razor Pages)](#ui-компоненты-razor-pages)
10. [Конфигурация и Инициализация](#конфигурация-и-инициализация)
11. [Фоновые сервисы](#фоновые-сервисы)
12. [О проекте](#о-проекте)

---

## 🎯 Обзор проекта

**FinanceHelper** — это веб-приложение для управления личными финансами с встроенным локальным ИИ (Qwen 2.5), которое обеспечивает:

✅ **Управление кошельками и транзакциями** — создание, редактирование, удаление финансовых счетов  
✅ **Категоризация расходов** — система категорий (доходы/расходы) с собственными и системными категориями  
✅ **ИИ-аналитика** — локальный анализ финансов без передачи данных в облако  
✅ **Чат с ИИ** — интерактивное общение с нейросетью о ваших финансах  
✅ **Автоматические отчеты** — еженедельные финансовые отчеты  
✅ **Безопасность** — аутентификация через Cookie, управление ролями (Admin, Moderator, User)  
✅ **Email уведомления** — отправка сообщений на Gmail  

---

## 🏗️ Архитектура проекта

```
┌─────────────────────────────────────────────┐
│         Blazor Server (UI Layer)            │
│  (Razor Components, Interactive Components) │
└──────────────┬──────────────────────────────┘
               │
┌──────────────▼──────────────────────────────┐
│     API Layer (Controllers, Services)       │
│  - IAccountService, ITransactionService     │
│  - IWalletService, ICategoryService         │
│  - IAiService, IEmailService                │
└──────────────┬──────────────────────────────┘
               │
┌──────────────▼──────────────────────────────┐
│      Data Layer (EF Core, DbContext)        │
│  ApplicationDbContext + Identity            │
│  Entities: User, Wallet, Transaction, etc.  │
└──────────────┬──────────────────────────────┘
               │
┌──────────────▼──────────────────────────────┐
│    Database (PostgreSQL)                    │
│  - Users (Identity), Wallets, Transactions  │
│  - Categories, ChatSessions, Reports        │
└─────────────────────────────────────────────┘
```

---

## 📂 Структура файлов

```
FinanceHelper/
├── Program.cs                        # 🔴 Точка входа приложения, DI контейнер
├── FinanceHelper.csproj              # 📦 Зависимости проекта
├── appsettings.json                  # ⚙️ Конфиг БД, Email, JWT
├── appsettings.Development.json      # ⚙️ Конфиг для разработки
│
├── Components/                       # 🎨 Blazor компоненты
│   ├── _Imports.razor               # Глобальные импорты
│   ├── App.razor                    # Корневой компонент
│   ├── Routes.razor                 # Маршруты приложения
│   ├── Layout/
│   │   ├── MainLayout.razor         # Основной макет страниц
│   │   ├── MainLayout.razor.css
│   │   ├── NavMenu.razor            # Боковое меню навигации
│   │   └── NavMenu.razor.css
│   └── Pages/                       # 📄 Страницы приложения
│       ├── Home.razor               # Главная страница (посадочная)
│       ├── Login.razor              # Страница входа
│       ├── Registr.razor            # Страница регистрации
│       ├── Wallet.razor             # Управление кошельками
│       ├── Transaction.razor        # История транзакций
│       ├── CreateTransaction.razor   # Добавление транзакции
│       ├── Categories.razor         # Управление категориями
│       ├── AiChat.razor             # Чат с ИИ
│       ├── AnalizeMonthly.razor     # Месячный анализ
│       ├── ChangePassword.razor     # Смена пароля
│       ├── ProfileDatailsAndSettings.razor # Профиль пользователя
│       ├── Error.razor              # Страница ошибок
│       └── [другие страницы].razor
│
├── Controllers/                     # 🎮 API контроллеры
│   └── AccountController.cs         # Endpoints для логина/регистрации/logout
│
├── Data/                            # 💾 Слой доступа к данным
│   └── ApplicationDbContext.cs      # EF Core DbContext + Identity
│
├── Models/                          # 📦 Модели данных
│   ├── Entities/                    # Основные классы данных
│   │   ├── User.cs                 # Пользователь (наследует IdentityUser)
│   │   ├── Wallet.cs               # Кошелек (счет)
│   │   ├── Transaction.cs          # Транзакция (операция)
│   │   ├── Category.cs             # Категория (системная или кастомная)
│   │   ├── ChatSession.cs          # Сеанс чата с ИИ
│   │   ├── ChatMessage.cs          # Сообщение в чате
│   │   ├── AIInsight.cs            # Результат ИИ-анализа
│   │   └── FinancialReport.cs      # Финансовый отчет
│   │
│   ├── Dtos/                        # Классы передачи данных
│   │   ├── UserLoginDto.cs         # Данные для входа
│   │   ├── UserRegisterDto.cs      # Данные для регистрации
│   │   ├── TransactionListItemDto.cs # DTO транзакции в списке
│   │   ├── TransationCreatDto.cs   # DTO для создания транзакции
│   │   ├── WalletSummaryDto.cs     # DTO кошелька (сводка)
│   │   ├── WalletCreatDto.cs       # DTO для создания кошелька
│   │   ├── CategoryDto.cs          # DTO категории
│   │   ├── CreatCategoryDto.cs     # DTO для создания категории
│   │   ├── ChatMessageDto.cs       # DTO сообщения чата
│   │   ├── ChatSessionDto.cs       # DTO сеанса чата
│   │   └── PagedResult.cs          # Обертка для пагинированных результатов
│   │
│   ├── Enums/                       # Перечисления
│   │   ├── TransactionType.cs      # Income / Expense
│   │   ├── CategoryType.cs         # Income / Expense
│   │   └── Currency.cs             # RUS, EUR, USD, TJS
│   │
│   └── Filters/                     # Фильтры поиска
│       └── TransactionFilters.cs   # Параметры для фильтрации транзакций
│
├── Services/                        # 🔧 Бизнес-логика
│   ├── Interfaces/                 # Интерфейсы сервисов
│   │   ├── IAccountService.cs      # Логин, регистрация, смена пароля
│   │   ├── ITransactionService.cs  # Работа с транзакциями
│   │   ├── IWalletService.cs       # Работа с кошельками
│   │   ├── ICategoryService.cs     # Работа с категориями
│   │   ├── IAiService.cs           # Интерфейс для ИИ сервиса
│   │   └── IEmailService.cs        # Отправка писем
│   │
│   ├── AccountService.cs            # Реализация аутентификации
│   ├── TransactionService.cs        # Логика работы с транзакциями
│   ├── WalletService.cs             # Логика работы с кошельками
│   ├── CategoryService.cs           # Логика работы с категориями
│   ├── AiService.cs                 # Логика интеграции с локальным ИИ (Qwen)
│   ├── EmailService.cs              # Отправка email через SMTP (Gmail)
│   └── ThemeService.cs              # Управление темой оформления
│
├── AutoMapper/                      # 🔄 Маппинг сущностей
│   └── MapperProfile.cs            # Конфигурация AutoMapper
│
├── MiddleWare/                      # 🔌 Middleware
│   └── CustomLoggingMiddleware.cs  # Логирование запросов
│
├── Seed/                            # 🌱 Инициализация данных
│   ├── Seeder.cs                   # Инициализация ролей и админ-пользователя
│   └── DbInitialized.cs            # Утилиты для инициализации БД
│
├── Workers/                         # ⚙️ Фоновые сервисы
│   └── AutoStaticBuilderWorker.cs  # MonthlyReportWorker - генерация отчетов каждые 15 дней
│
├── Response/                        # 📤 Обертка для ответов API
│   └── Response.cs                 # Генерик класс для унифицированных ответов
│
├── Migrations/                      # 📜 История миграций БД
│   ├── 20260123151614_Initial.cs
│   ├── 20260124121352_SEcond.cs
│   ├── 20260124123528_Third.cs
│   ├── 20260127035358_Last.cs
│   ├── 20260127113908_Last_i_know).cs
│   └── ApplicationDbContextModelSnapshot.cs
│
├── wwwroot/                         # 🌐 Статические файлы
│   ├── app.css                     # Стили приложения
│   ├── site.css                    # Базовые стили
│   └── lib/                        # Внешние библиотеки
│
├── Properties/
│   └── launchSettings.json         # Настройки запуска (порты, профили)
│
├── bin/ & obj/                     # 📦 Скомпилированные файлы
└── [другие директории]/
```

---

## 🗂️ Модели данных (Entities)

### 1️⃣ **User.cs** — Пользователь
**Путь:** `Models/Entities/User.cs`  
**Базовый класс:** `IdentityUser<int>` (встроенный класс ASP.NET Identity)

```csharp
public class User : IdentityUser<int>
{
    [Required]
    [StringLength(50, MinimumLength = 2)]
    public string Fullname { get; set; }          // Полное имя пользователя
    
    public List<Wallet> Wallets { get; set; }    // Связь 1:N — у пользователя много кошельков
}
```

**Поля из IdentityUser:**
- `Id` (int) — уникальный идентификатор
- `UserName` (string) — имя пользователя для входа
- `Email` (string) — электронная почта
- `PhoneNumber` (string) — телефон
- `PasswordHash` (string) — хеш пароля (система Identity)

**Связи:**
- → `Wallets` (1:N) — пользователь владеет несколькими кошельками

---

### 2️⃣ **Wallet.cs** — Кошелек (счет)
**Путь:** `Models/Entities/Wallet.cs`

```csharp
public class Wallet
{
    public int Id { get; set; }                    // Уникальный ID
    public string Name { get; set; }               // Название кошелька (например, "Основной счет")
    public decimal Balance { get; set; }           // Текущий баланс
    public Currency Currency { get; set; }        // Валюта (RUS, EUR, USD, TJS)
    public string ColorHex { get; set; }           // Цвет для UI (например, "#FF5733")
    
    public int UserId { get; set; }                // FK к User
    public User User { get; set; }                 // Навигационное свойство
    
    public List<Transaction> Transactions { get; set; } // Все транзакции кошелька (1:N)
}
```

**Связи:**
- → `User` (N:1) — каждый кошелек принадлежит одному пользователю
- → `Transactions` (1:N) — кошелек содержит много транзакций

---

### 3️⃣ **Transaction.cs** — Транзакция (операция)
**Путь:** `Models/Entities/Transaction.cs`

```csharp
public class Transaction
{
    public int Id { get; set; }                    // Уникальный ID
    public decimal Amount { get; set; }            // Сумма операции
    public string Comment { get; set; }            // Комментарий (например, "Продукты")
    public DateTime Timestamp { get; set; }       // Дата и время операции
    
    public int WalletId { get; set; }              // FK к Wallet
    public virtual Wallet Wallet { get; set; }    // Навигационное свойство
    
    public CategoryType Type { get; set; }        // Income или Expense
    
    public int CategoryId { get; set; }            // FK к Category
    public virtual Category Category { get; set; } // Категория операции
    
    public int UserId { get; set; }                // FK к User
    public virtual User User { get; set; }        // Пользователь
}
```

**Связи:**
- → `Wallet` (N:1) — транзакция относится к одному кошельку
- → `Category` (N:1) — транзакция относится к одной категории
- → `User` (N:1) — транзакция принадлежит пользователю

---

### 4️⃣ **Category.cs** — Категория
**Путь:** `Models/Entities/Category.cs`

```csharp
public class Category
{
    public int Id { get; set; }                    // Уникальный ID
    public int? UserId { get; set; }               // FK к User (nullable — для системных категорий)
    public string Name { get; set; }               // Название (например, "Продукты")
    public string Icon { get; set; }               // Иконка (emoji или путь)
    public CategoryType Type { get; set; }        // Income или Expense
    public bool IsSystem { get; set; }             // true — системная (для всех), false — кастомная
    public string ColorHex { get; set; }           // Цвет для UI
}
```

**Логика:**
- Если `IsSystem = true` и `UserId = null` → это системная категория (видна всем)
- Если `IsSystem = false` и `UserId != null` → это личная категория пользователя

---

### 5️⃣ **ChatSession.cs** — Сеанс чата
**Путь:** `Models/Entities/ChatSession.cs`

```csharp
public class ChatSession
{
    public int Id { get; set; }                    // Уникальный ID
    public string Title { get; set; }              // Название чата (например, "Мой первый чат")
    
    public int UserId { get; set; }                // FK к User
    public User User { get; set; }                 // Пользователь
    
    public DateTime CreatedAt { get; set; }       // Дата создания
    
    public List<ChatMessage> Messages { get; set; } // Все сообщения в этом сеансе (1:N)
}
```

---

### 6️⃣ **ChatMessage.cs** — Сообщение чата
**Путь:** `Models/Entities/ChatMessage.cs`

```csharp
public class ChatMessage
{
    public int Id { get; set; }                    // Уникальный ID
    
    public int ChatSessionId { get; set; }         // FK к ChatSession
    public ChatSession ChatSession { get; set; }  // Сеанс чата
    
    public string Role { get; set; }               // "user" или "assistant"
    public string Content { get; set; }            // Текст сообщения
    
    public DateTime Timestamp { get; set; }       // Дата сообщения
}
```

---

### 7️⃣ **AIInsight.cs** — ИИ Инсайт
**Путь:** `Models/Entities/AIInsight.cs`

```csharp
public class AIInsight
{
    public int Id { get; set; }                    // Уникальный ID
    
    public int TransactionId { get; set; }         // FK к Transaction
    public Transaction Transaction { get; set; }  // Транзакция, которую анализировал ИИ
    
    public string ThinkingProcess { get; set; }   // Промежуточные мысли ИИ (thinking>)
    public string FinalResponse { get; set; }     // Итоговый ответ ИИ
    
    public DateTime CreatedAt { get; set; }       // Когда был создан инсайт
}
```

---

### 8️⃣ **FinancialReport.cs** — Финансовый отчет
**Путь:** `Models/Entities/FinancReport.cs`

```csharp
public class FinancialReport
{
    public int Id { get; set; }                    // Уникальный ID
    
    public int UserId { get; set; }                // FK к User
    public string Content { get; set; }            // Содержание отчета (от ИИ)
    
    public DateTime CreatedAt { get; set; }       // Дата создания
}
```

---

## 📦 DTO классы

DTO (Data Transfer Object) — легкие классы для передачи данных между слоями, без отслеживания EF Core.

**Путь:** `Models/Dtos/`

| DTO | Назначение |
|-----|-----------|
| `UserLoginDto` | Данные для входа (Username, Password) |
| `UserRegisterDto` | Данные для регистрации (FirstName, LastName, Username, Email, Password, PhoneNumber) |
| `UserProfileDto` | Информация профиля пользователя |
| `TransactionListItemDto` | Транзакция в списке (Id, Amount, Comment, Date, CategoryName, Type, WalletName) |
| `TransationCreatDto` | Создание транзакции (Amount, Comment, WalletId, CategoryId, Timestamp) |
| `WalletSummaryDto` | Кошелек (Id, Name, Balance, Currency, ColorHex) |
| `WalletCreatDto` | Создание кошелька (Name, Balance, Currency, ColorHex) |
| `CategoryDto` | Категория (Id, Name, Icon, Type, IsSystem, ColorHex) |
| `CreatCategoryDto` | Создание категории (Name, Icon, Type, ColorHex) |
| `ChatMessageDto` | Сообщение чата (Id, Role, Content, Timestamp) |
| `ChatSessionDto` | Сеанс чата (Id, Title, CreatedAt, Messages) |
| `PagedResult<T>` | Результат с пагинацией (Items, TotalCount, PageNumber, PageSize) |
| `TransactionFilters` | Фильтры поиска (UserId, PageNumber, PageSize, FromDate, ToDate, WalletId, CategoryId, Type) |
| `Verify2FaDto` | Верификация 2FA (Code) |

---

## 🔢 Перечисления (Enums)

**Путь:** `Models/Enums/`

### **TransactionType.cs**
```csharp
public enum TransactionType
{
    Income = 0,      // Доход
    Expense = 1      // Расход
}
```

### **CategoryType.cs**
```csharp
public enum CategoryType
{
    Income = 0,      // Категория доходов
    Expense = 1      // Категория расходов
}
```

### **Currency.cs**
```csharp
public enum Currency
{
    RUS = 0,         // Российский рубль
    EUR = 1,         // Евро
    USD = 2,         // Доллар США
    TJS = 3          // Таджикский сомони
}
```

---

## 🔧 Сервисы

### **1. IAccountService / AccountService**
**Путь:** `Services/Interfaces/IAccountService.cs` → `Services/AccountService.cs`

**Методы:**
```csharp
Task<Response<LoginResponseDto>> LoginAsync(LoginDto loginDto)
    // Вход пользователя по Username + Password
    // Создает Claims: Name, Email, FullName
    // Возвращает User и Claims

Task<Response<RegisterDto>> RegisterAsync(RegisterDto model)
    // Регистрация нового пользователя
    // Валидирует и создает User через UserManager
    
Task<Response<string>> ChangePasswordAsync(ChangePasswordModel model, string userId)
    // Смена пароля пользователя
    // Обновляет Cookies сеанса
```

**Использует:** `UserManager<User>`, `SignInManager<User>`

---

### **2. ITransactionService / TransactionService**
**Путь:** `Services/Interfaces/ITransactionService.cs` → `Services/TransactionService.cs`

**Методы:**
```csharp
Task<Response<PagedResult<TransactionDto>>> GetTransactionsAsync(TransactionFilters filters)
    // Получить транзакции с пагинацией и фильтрами
    // Фильтры: UserId, FromDate, ToDate, WalletId, CategoryId, Type
    // Включает кэширование (MemoryCache)
    // Параметры: PageNumber, PageSize (для пагинации)
    
Task<Response<TransactionDto>> AddTransactionAsync(TransactionCreateDto dto, int userId)
    // Добавить новую транзакцию
    // Обновляет баланс Wallet
    // Инвалидирует кэш
    
Task<Response<TransactionDto>> UpdateTransactionAsync(TransactionDto dto, int userId)
    // Обновить транзакцию (изменить сумму, комментарий, дату)
    
Task<Response<string>> DeleteTransactionAsync(int id, int userId)
    // Удалить транзакцию
    // Откатывает баланс Wallet
```

**Использует:** `ApplicationDbContext`, `IMapper`, `IMemoryCache`, `IWalletService`

---

### **3. IWalletService / WalletService**
**Путь:** `Services/Interfaces/IWalletService.cs` → `Services/WalletService.cs`

**Методы:**
```csharp
Task<Response<List<WalletSummaryDto>>> GetWalletsAsync(int userId)
    // Получить все кошельки пользователя
    // Кэшируется на 10 минут
    
Task<Response<WalletSummaryDto>> GetWalletByIdAsync(int id)
    // Получить конкретный кошелек по ID
    
Task<Response<WalletSummaryDto>> AddWalletAsync(WalletCreateDto walletDto, int userId)
    // Добавить новый кошелек
    // Инвалидирует кэш списка кошельков
    
Task<Response<WalletSummaryDto>> UpdateWalletAsync(WalletSummaryDto walletDto)
    // Обновить название или валюту кошелька
```

**Использует:** `ApplicationDbContext`, `IMapper`, `IMemoryCache`

---

### **4. ICategoryService / CategoryService**
**Путь:** `Services/Interfaces/ICategoryService.cs` → `Services/CategoryService.cs`

**Методы:**
```csharp
Task<Response<List<CategoryDto>>> GetCategoryAsync(int userId)
    // Получить категории: системные + личные пользователя
    // Логика: WHERE (IsSystem == true OR UserId == userId)
    
Task<Response<CategoryDto>> AddCategoryAsync(CreatCategoryDto categoryDto, int userId)
    // Добавить личную категорию для пользователя
    // IsSystem = false автоматически
    
Task<Response<CategoryDto>> UpdateCategoryAsync(CategoryDto categoryDto, int userId)
    // Обновить категорию (только личные)
    // Защита: нельзя менять системные категории
    
Task<Response<string>> DeleteCategoryAsync(int id, int userId)
    // Удалить категорию (только личные)
```

**Использует:** `ApplicationDbContext`, `IMapper`, `IMemoryCache`

---

### **5. IAiService / LocalAiService**
**Путь:** `Services/Interfaces/IAiService.cs` → `Services/AiService.cs`

**Методы:**
```csharp
Task<Response<string>> GetFinancialAdviceAsync(int userId)
    // Получить финансовый совет от ИИ
    // 1. Берет последние 30 транзакций
    // 2. Берет общий баланс всех кошельков
    // 3. Отправляет в локальную ИИ (http://localhost:1234/v1/chat/completions)
    // 4. Возвращает ответ с анализом
    
Task<Response<string>> GetBiWeeklyReportAsync(int userId)
    // Сгенерировать двухнедельный отчет
    // Используется в фоновом воркере
    
Task<Response<ChatSessionDto>> GetChatHistoryAsync(int userId)
    // Получить историю чатов пользователя
```

**Подключается к локальной ИИ:**
- **URL:** `http://localhost:1234/v1/chat/completions`
- **Модель:** Qwen 2.5 (локально установленная)
- **Формат:** OpenAI-compatible API

**Фомат запроса к ИИ:**
```json
{
  "model": "qwen2.5",
  "messages": [
    {
      "role": "user",
      "content": "Данные о финансах...\nПроанализируй и дай совет."
    }
  ]
}
```

**Обработка ответа ИИ:**
```xml
<thinking>
Промежуточные мысли, анализ, расчеты...
</thinking>

Итоговый советский ответ пользователю.
```

---

### **6. IEmailService / EmailService**
**Путь:** `Services/Interfaces/IEmailService.cs` → `Services/EmailService.cs`

**Методы:**
```csharp
void SendEmail(MessageDto message, TextFormat format)
    // Отправить email через Gmail SMTP
    // message.To — список email адресов
    // message.Subject — тема письма
    // message.Content — содержание
    // format — Html или Plain text
```

**Конфигурация (appsettings.json):**
```json
"EmailConfiguration": {
    "From": "alikmirzoev1999@gmail.com",
    "SmtpServer": "smtp.gmail.com",
    "Port": 465,
    "UserName": "alikmirzoev1999@gmail.com",
    "Password": "lerugsgqxnbacmgi"  // App Password, не основной пароль!
}
```

---

### **7. ThemeService**
**Путь:** `Services/ThemeService.cs`

Управление темой оформления (светлая/темная тема) приложения.

---

## 🎮 Контроллеры

### **AccountController**
**Путь:** `Controllers/AccountController.cs`

| Endpoint | Метод | Описание |
|----------|-------|---------|
| `/account/login` | POST | Вход пользователя (форма Username + Password) |
| `/account/register` | POST | Регистрация нового пользователя |
| `/account/logout` | GET | Выход из системы, очистка Cookies |
| `/account/change-password` | POST | Смена пароля (форма: OldPassword, NewPassword, ConfirmPassword) |

**Пример регистрации:**
```csharp
[HttpPost("register")]
public async Task<IActionResult> Register([FromForm] RegisterDto registerDto)
{
    var response = await accountService.RegisterAsync(registerDto);
    return Redirect("/login?message=Registration successful! Please login.");
}
```

---

## 🎨 UI компоненты (Razor Pages)

**Путь:** `Components/Pages/`

### **1. Home.razor** — Главная страница
- Посадочная страница (landing page)
- Информация о приложении
- Кнопки "Начать бесплатно" и "Узнать больше"
- Показывает преимущества (Приватность, ИИ Аналитик, Отчеты)
- Инжектирует: `IWalletService`, `IAiService`, `NavigationManager`

### **2. Login.razor** — Страница входа
- Форма с Username и Password
- Использует метод POST к `/account/login`
- Антифорджерийная защита (`AntiforgeryToken`)
- Ссылка на регистрацию

### **3. Registr.razor** — Страница регистрации
- Форма регистрации (First Name, Last Name, Username, Email, Password, Phone)
- Использует метод POST к `/account/register`

### **4. Wallet.razor** — Управление кошельками
- Список всех кошельков пользователя
- Кнопка "Добавить кошелек"
- Показывает баланс в разных валютах
- Инжектирует: `IWalletService`

### **5. Transaction.razor** — История транзакций
- Таблица/список транзакций с фильтрацией
- Фильтры: Дата от/до, Кошелек, Категория, Тип (Доход/Расход)
- Пагинация
- Кнопка "Добавить транзакцию"
- Инжектирует: `ITransactionService`, `IWalletService`, `ICategoryService`

### **6. CreateTransaction.razor** — Добавление транзакции
- Форма с полями: Сумма, Категория, Кошелек, Дата, Комментарий
- Выпадающие списки для категорий и кошельков
- Инжектирует: `ITransactionService`, `ICategoryService`, `IWalletService`

### **7. Categories.razor** — Управление категориями
- Список категорий (системные + личные)
- Кнопка "Добавить категорию"
- Редактирование личных категорий
- Удаление личных категорий
- Инжектирует: `ICategoryService`

### **8. AiChat.razor** — Чат с ИИ
- Интерактивный чат с Qwen 2.5
- История чатов слева (боковая панель)
- Кнопка "Новый чат"
- Поле ввода сообщения
- Микрофон для голосового ввода (VoiceRecognition)
- Инжектирует: `IAiService`, `AuthenticationStateProvider`, `IJSRuntime`

### **9. AnalizeMonthly.razor** — Месячный анализ
- Графики расходов/доходов по категориям
- Общая статистика по месяцам
- Сравнение с предыдущим месяцем
- Инжектирует: `ITransactionService`, `IWalletService`

### **10. ChangePassword.razor** — Смена пароля
- Форма с полями: Старый пароль, Новый пароль, Подтверждение
- Отправляет запрос к `/account/change-password`

### **11. ProfileDatailsAndSettings.razor** — Профиль и настройки
- Информация пользователя (Имя, Email, Телефон)
- Редактирование профиля
- Настройки тему оформления (светлая/темная)
- Ссылка на смену пароля

### **12. Error.razor** — Страница ошибок
- Отображает ошибки приложения
- Дебаг информация (в режиме разработки)

---

## ⚙️ Конфигурация и Инициализация

### **Program.cs** — Точка входа
**Путь:** `Program.cs`

**Основные этапы:**

1. **Настройка логирования**
   ```csharp
   builder.Logging.ClearProviders();
   builder.Logging.AddConsole();
   builder.Logging.SetMinimumLevel(LogLevel.Debug);
   ```

2. **Подключение БД (PostgreSQL)**
   ```csharp
   builder.Services.AddDbContext<ApplicationDbContext>(options =>
       options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
   ```

3. **Настройка Identity & Authentication**
   ```csharp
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

   builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
       .AddCookie(options =>
       {
           options.Cookie.Name = "auth_ticket";
           options.Cookie.HttpOnly = true;           // ✅ Защита от JS
           options.Cookie.SameSite = SameSiteMode.Strict;
           options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
           options.LoginPath = "/account/login";
       });
   ```

4. **Blazor Components**
   ```csharp
   builder.Services.AddRazorComponents()
       .AddInteractiveServerComponents();
   ```

5. **Регистрация пользовательских сервисов**
   ```csharp
   builder.Services.AddScoped<ThemeService>();
   builder.Services.AddScoped<IAccountService, AccountService>();
   builder.Services.AddScoped<ITransactionService, TransactionService>();
   builder.Services.AddScoped<IWalletService, WalletService>();
   builder.Services.AddScoped<ICategoryService, CategoryService>();
   builder.Services.AddScoped<IAiService, LocalAiService>();
   builder.Services.AddScoped<IEmailService, EmailService>();
   ```

6. **Фоновый воркер**
   ```csharp
   builder.Services.AddHostedService<MonthlyReportWorker>();
   ```

7. **Инициализация БД**
   ```csharp
   using (var scope = app.Services.CreateScope())
   {
       var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
       var seeder = scope.ServiceProvider.GetRequiredService<Seeder>();
       
       await context.Database.MigrateAsync();      // Применить миграции
       await seeder.SeedRole();                    // Создать роли
       await seeder.SeedUser();                    // Создать админа
   }
   ```

---

### **appsettings.json** — Конфигурация

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  
  "ConnectionStrings": {
    "DefaultConnection": "server=localhost;port=5432;database=Final_Exam_FinanceHelper_01;user id=postgres;password=maradona@$$34"
  },
  
  "JWT": {
    "Key": "ThisIsASecureKeyWithAtLeast32Characters123!",
    "Issuer": "WebAPIAuthDemoProject",
    "Audience": "dotnet18"
  },
  
  "EmailConfiguration": {
    "From": "alikmirzoev1999@gmail.com",
    "SmtpServer": "smtp.gmail.com",
    "Port": 465,
    "UserName": "alikmirzoev1999@gmail.com",
    "Password": "lerugsgqxnbacmgi"
  }
}
```

---

### **ApplicationDbContext.cs** — EF Core контекст

```csharp
public class ApplicationDbContext : IdentityDbContext<User, IdentityRole<int>, int>
{
    // Таблицы основного приложения
    public DbSet<Category> Categories { get; set; }
    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<Wallet> Wallets { get; set; }
    public DbSet<AIInsight> AiInsights { get; set; }
    public DbSet<FinancialReport> Reports { get; set; }
    public DbSet<ChatSession> ChatSessions { get; set; }
    public DbSet<ChatMessage> ChatMessages { get; set; }
    
    // DbSet<User> встроен в IdentityDbContext
    // DbSet<IdentityRole<int>> встроен в IdentityDbContext
}
```

---

## ⚙️ Фоновые сервисы

### **MonthlyReportWorker** — Генератор отчетов
**Путь:** `Workers/AutoStaticBuilderWorker.cs`

**Логика:**
```
Каждые 24 часа:
└─ Для каждого пользователя:
   └─ Если с момента последнего отчета прошло > 15 дней:
      └─ Вызвать IAiService.GetBiWeeklyReportAsync(userId)
      └─ Сохранить результат в FinancialReport
      └─ Залогировать успешное сохранение
```

**Использует:** `IServiceScopeFactory`, `ILogger`, `IAiService`, `ApplicationDbContext`

---

## 🔄 Маппинг данных (AutoMapper)

**Путь:** `AutoMapper/MapperProfile.cs`

Конфигурирует маппинг между Entity классами и DTO:
- `User` ↔ `UserProfileDto`
- `Wallet` ↔ `WalletSummaryDto`
- `Transaction` ↔ `TransactionListItemDto`
- `Category` ↔ `CategoryDto`
- `ChatSession` ↔ `ChatSessionDto`
- `ChatMessage` ↔ `ChatMessageDto`

---

## 📊 Поток данных (Data Flow)

### Пример: Добавление транзакции

```
1️⃣ Пользователь на странице CreateTransaction.razor
   └─ Заполняет форму (сумма, категория, кошелек, дата)
   └─ Нажимает "Добавить"

2️⃣ Razor компонент отправляет запрос
   └─ Вызывает ITransactionService.AddTransactionAsync(dto, userId)

3️⃣ TransactionService обрабатывает
   └─ Находит Category и Wallet в БД
   └─ Создает новый объект Transaction
   └─ Обновляет Wallet.Balance
   └─ Сохраняет в БД через context.SaveChangesAsync()

4️⃣ Инвалидирует кэш
   └─ memoryCache.Remove($"trans_user_{userId}_...")

5️⃣ Маппирует в DTO через AutoMapper
   └─ Transaction → TransactionDto

6️⃣ Возвращает Response<TransactionDto>
   └─ StatusCode = 201 (Created)
   └─ Message = "Успешно"
   └─ Data = новая транзакция (DTO)

7️⃣ Razor компонент обновляет UI
   └─ Показывает уведомление об успехе
   └─ Обновляет список транзакций
```

---

## 🌳 Структура базы данных (EF Core)

### Таблицы:

1. **AspNetUsers** (Identity)
   - Id, UserName, Email, PasswordHash, PhoneNumber, Fullname, ...

2. **AspNetRoles** (Identity)
   - Id, Name (Admin, Moderator, User)

3. **AspNetUserRoles** (Identity)
   - UserId, RoleId

4. **Wallets**
   - Id, Name, Balance, Currency, ColorHex, UserId, ...

5. **Categories**
   - Id, Name, Icon, Type, IsSystem, ColorHex, UserId, ...

6. **Transactions**
   - Id, Amount, Comment, Timestamp, Type, WalletId, CategoryId, UserId, ...

7. **ChatSessions**
   - Id, Title, UserId, CreatedAt, ...

8. **ChatMessages**
   - Id, ChatSessionId, Role, Content, Timestamp, ...

9. **AIInsights**
   - Id, TransactionId, ThinkingProcess, FinalResponse, CreatedAt, ...

10. **Reports** (FinancialReport)
    - Id, UserId, Content, CreatedAt, ...

---

## 🎯 Итоговое описание проекта

### Что делает FinanceHelper?

**FinanceHelper** — это полнофункциональное веб-приложение для управления личными финансами с интеграцией локального ИИ. 

#### Основные функции:

✅ **Управление финансами**
- Создание и управление несколькими кошельками в разных валютах (RUS, EUR, USD, TJS)
- Полная история транзакций (доходы/расходы) с фильтрацией по датам, категориям, типам
- Автоматический пересчет балансов при добавлении/удалении операций

✅ **Система категоризации**
- Встроенные системные категории (видны всем пользователям)
- Личные категории (создает каждый пользователь)
- Быстрая категоризация операций через выпадающие списки

✅ **ИИ-аналитика (Локальный Qwen 2.5)**
- Анализ финансов по последним операциям (без отправки данных в облако!)
- Интерактивный чат с ИИ для вопросов о деньгах
- Автоматическое сгенерирование финансовых отчетов каждые 15 дней
- Советы по экономии на основе анализа расходов

✅ **Безопасность**
- Аутентификация через Cookies с HttpOnly флагом (защита от XSS)
- Система ролей (Admin, Moderator, User)
- Хеширование паролей через ASP.NET Identity
- Изоляция данных пользователей (каждый видит только свои данные)

✅ **Уведомления**
- Email-уведомления через Gmail SMTP
- Может отправлять отчеты или напоминания на почту

✅ **Кэширование**
- MemoryCache для быстрого доступа к часто используемым данным
- Автоматическое инвалидирование кэша при изменениях

✅ **Веб-интерфейс (Blazor Server)**
- Интерактивные Razor компоненты (не требует JavaScript для функционала)
- Адаптивный дизайн с Bootstrap 5
- Темная/светлая тема
- Таблицы, графики, модальные окна

---

### Технический стек:

```
Frontend:     Blazor Server Components, Bootstrap 5, CSS3
Backend:      ASP.NET Core 9.0 (C#)
ORM:          Entity Framework Core 9.0
Auth:         ASP.NET Identity (Cookies)
Database:     PostgreSQL
ИИ:           Qwen 2.5 (локально через HTTP)
Маппинг:      AutoMapper
Email:        MailKit (Gmail SMTP)
Кэш:          MemoryCache (in-memory)
```

---

### Пример использования:

1. **Пользователь регистрируется** → система создает ему User и роль "User"
2. **Создает несколько кошельков** → "Зарплата" (USD), "Сбережения" (EUR)
3. **Добавляет транзакции** → расходы на продукты, доходы из бонусов
4. **Открывает чат с ИИ** → получает советы типа "Ты потратил 40% на еду, это много!"
5. **Просматривает отчет** → система автоматически создает график расходов за 15 дней
6. **Меняет пароль** → для безопасности

---

## 📁 Файловая структура детально

```
FinanceHelper.sln                      # 🔴 Решение Visual Studio
│
└─ FinanceHelper/                      # 🎯 Основной проект
   ├─ Program.cs                       # 140 строк - точка входа, DI, конфигурация
   ├─ FinanceHelper.csproj            # Зависимости (Npgsql, MailKit, AutoMapper, etc)
   ├─ appsettings.json                # PostgreSQL connection, Gmail config
   ├─ appsettings.Development.json    # Конфиг для разработки
   │
   ├─ 📂 Components/                  # Blazor UI
   │  ├─ _Imports.razor               # using для всех компонентов
   │  ├─ App.razor                    # Корневой компонент
   │  ├─ Routes.razor                 # Маршруты приложения
   │  │
   │  ├─ 📂 Layout/
   │  │  ├─ MainLayout.razor          # Основной макет (navbar + sidebar + content)
   │  │  ├─ MainLayout.razor.css      # Стили макета
   │  │  ├─ NavMenu.razor             # Левое меню навигации
   │  │  └─ NavMenu.razor.css         # Стили меню
   │  │
   │  └─ 📂 Pages/                    # Страницы (маршруты)
   │     ├─ Home.razor                # @page "/" - посадочная страница (123 строк)
   │     ├─ Login.razor               # @page "/login" - форма входа
   │     ├─ Registr.razor             # @page "/register" - форма регистрации
   │     ├─ Wallet.razor              # @page "/wallet" - управление кошельками
   │     ├─ Transaction.razor         # @page "/transaction" - история операций
   │     ├─ Transaction.razor.css     # Стили таблицы
   │     ├─ CreateTransaction.razor   # @page "/create-transaction" - добавление
   │     ├─ Categories.razor          # @page "/categories" - управление категориями
   │     ├─ AiChat.razor              # @page "/aichat" - чат с ИИ (138 строк)
   │     ├─ AnalizeMonthly.razor      # @page "/monthly-report" - анализ за месяц
   │     ├─ ChangePassword.razor      # @page "/change-password" - смена пароля
   │     ├─ ChangePassword.razor.css  # Стили формы
   │     ├─ ProfileDatailsAndSettings.razor # @page "/profile" - профиль и настройки
   │     └─ Error.razor               # Страница ошибок
   │
   ├─ 📂 Controllers/                 # API Endpoints
   │  └─ AccountController.cs         # POST /account/login, register; GET /account/logout
   │
   ├─ 📂 Data/                        # EF Core контекст
   │  └─ ApplicationDbContext.cs      # 35 строк - DbSets, наследует IdentityDbContext
   │
   ├─ 📂 Models/                      # Модели данных
   │  ├─ 📂 Entities/                 # Основные классы БД (EF Core)
   │  │  ├─ User.cs                   # IdentityUser с Fullname и Wallets
   │  │  ├─ Wallet.cs                 # Кошелек: Name, Balance, Currency, ColorHex
   │  │  ├─ Transaction.cs            # Операция: Amount, Comment, Type, Category, Wallet
   │  │  ├─ Category.cs               # Категория: Name, Type, IsSystem, UserId (nullable)
   │  │  ├─ ChatSession.cs            # Сеанс чата: Title, CreatedAt, Messages
   │  │  ├─ ChatMessage.cs            # Сообщение: Role, Content, Timestamp
   │  │  ├─ AIInsight.cs              # ИИ анализ: ThinkingProcess, FinalResponse
   │  │  ├─ ChangePasswordModel.cs    # DTO для смены пароля
   │  │  └─ FinancReport.cs           # Финансовый отчет: Content, CreatedAt
   │  │
   │  ├─ 📂 Dtos/                     # Классы передачи данных
   │  │  ├─ UserLoginDto.cs           # Username, Password
   │  │  ├─ UserRegisterDto.cs        # FirstName, LastName, Email, Phone
   │  │  ├─ UserProfileDto.cs         # Информация профиля
   │  │  ├─ UserIDentityDto/          # Папка с DTO идентити
   │  │  ├─ TransactionListItemDto.cs # DTO для списка операций
   │  │  ├─ TransationCreatDto.cs     # DTO для создания операции
   │  │  ├─ WalletSummaryDto.cs       # DTO кошелька
   │  │  ├─ WalletCreatDto.cs         # DTO для создания кошелька
   │  │  ├─ CategoryDto.cs            # DTO категории
   │  │  ├─ CreatCategoryDto.cs       # DTO для создания категории
   │  │  ├─ ChatMessageDto.cs         # DTO сообщения чата
   │  │  ├─ ChatSessionDto.cs         # DTO сеанса чата
   │  │  ├─ PagedResult.cs            # Обертка: Items, TotalCount, PageNumber, PageSize
   │  │  ├─ TransactionFilters.cs     # Фильтры поиска операций
   │  │  └─ Verify2FaDto.cs           # Верификация 2FA
   │  │
   │  ├─ 📂 Enums/                    # Перечисления
   │  │  ├─ TransactionType.cs        # Income, Expense
   │  │  ├─ CategoryType.cs           # Income, Expense
   │  │  └─ Currency.cs               # RUS, EUR, USD, TJS
   │  │
   │  └─ 📂 Filters/                  # Фильтры (папка пока пуста)
   │     └─ (здесь могут быть глобальные фильтры)
   │
   ├─ 📂 Services/                    # Бизнес-логика
   │  ├─ 📂 Interfaces/               # Контракты сервисов
   │  │  ├─ IAccountService.cs        # Login, Register, ChangePassword
   │  │  ├─ ITransactionService.cs    # GetTransactions, AddTransaction, Delete
   │  │  ├─ IWalletService.cs         # GetWallets, AddWallet, UpdateWallet
   │  │  ├─ ICategoryService.cs       # GetCategories, AddCategory, DeleteCategory
   │  │  ├─ IAiService.cs             # GetFinancialAdvice, GetBiWeeklyReport
   │  │  └─ IEmailService.cs          # SendEmail
   │  │
   │  ├─ AccountService.cs            # 108 строк - реализация аутентификации
   │  ├─ TransactionService.cs        # 173 строк - логика операций (кэш, пагинация)
   │  ├─ WalletService.cs             # 112 строк - логика кошельков
   │  ├─ CategoryService.cs           # 108 строк - логика категорий (системные + личные)
   │  ├─ AiService.cs                 # 313 строк - интеграция с локальной ИИ Qwen
   │  ├─ EmailService.cs              # 69 строк - отправка email через MailKit
   │  └─ ThemeService.cs              # Управление темой (light/dark)
   │
   ├─ 📂 AutoMapper/                  # Маппинг сущностей
   │  └─ MapperProfile.cs             # Конфигурация AutoMapper (Entity → DTO)
   │
   ├─ 📂 MiddleWare/                  # Middleware
   │  └─ CustomLoggingMiddleware.cs   # Логирование HTTP запросов
   │
   ├─ 📂 Seed/                        # Инициализация данных
   │  ├─ Seeder.cs                    # 71 строк - SeedRole(), SeedUser() для инициализации
   │  └─ DbInitialized.cs             # Утилиты инициализации БД
   │
   ├─ 📂 Workers/                     # Фоновые сервисы
   │  └─ AutoStaticBuilderWorker.cs  # 74 строк - MonthlyReportWorker (генерирует отчеты)
   │
   ├─ 📂 Response/                    # Обертки ответов
   │  └─ Response.cs                  # Генерик: StatusCode, Message, Data
   │
   ├─ 📂 Migrations/                  # История БД (EF Core)
   │  ├─ 20260123151614_Initial.cs                      # Первая миграция
   │  ├─ 20260124121352_SEcond.cs                       # Вторая миграция
   │  ├─ 20260124123528_Third.cs                        # Третья миграция
   │  ├─ 20260127035358_Last.cs                         # Четвертая миграция
   │  ├─ 20260127113908_Last_i_know).cs                 # Пятая миграция
   │  └─ ApplicationDbContextModelSnapshot.cs           # Снимок текущей БД
   │
   ├─ 📂 Properties/                  # Свойства проекта
   │  └─ launchSettings.json          # Настройки запуска (порты: 5130, 7130)
   │
   ├─ 📂 wwwroot/                     # Статические файлы (HTML, CSS, JS)
   │  ├─ app.css                      # Стили приложения
   │  ├─ site.css                     # Базовые стили
   │  └─ 📂 lib/                      # Внешние библиотеки (Bootstrap, jQuery, etc)
   │
   ├─ 📂 bin/                         # Скомпилированный код (Release/Debug)
   │  └─ Debug/
   │     └─ net9.0/                   # .NET 9.0 binaries
   │
   └─ 📂 obj/                         # Промежуточные файлы сборки
      ├─ FinanceHelper.csproj.nuget.dgspec.json
      ├─ project.assets.json
      └─ Debug/
```

---

## 🔐 Безопасность

✅ **Cookie HttpOnly** — защита от XSS атак  
✅ **SameSite=Strict** — защита от CSRF  
✅ **Secure флаг** — только HTTPS  
✅ **Хеширование паролей** — через Identity  
✅ **Изоляция данных** — каждый видит свои операции  
✅ **Система ролей** — Admin, Moderator, User  

---

## 🚀 Технический стек

| Компонент | Версия | Назначение |
|-----------|--------|-----------|
| **.NET** | 9.0 | Основной фреймворк |
| **ASP.NET Core** | 9.0 | Web-сервер |
| **Entity Framework Core** | 9.0 | ORM, работа с БД |
| **PostgreSQL** | 15+ | База данных |
| **Npgsql** | 9.0.4 | Driver для PostgreSQL |
| **ASP.NET Identity** | 9.0.11 | Аутентификация и ролии |
| **Blazor Server** | 9.0 | Интерактивный UI |
| **Bootstrap** | 5.x | CSS фреймворк |
| **AutoMapper** | 12.0.1 | Маппинг объектов |
| **MailKit** | 4.14.1 | Email отправка |
| **Qwen 2.5** | Latest | Локальная ИИ (HTTP API) |
| **MemoryCache** | встроена | Кэширование |

---

## 📞 Контакты и конфигурация

- **Email:** alikmirzoev1999@gmail.com
- **БД:** localhost:5432 (PostgreSQL)
- **ИИ:** http://localhost:1234/v1/chat/completions (Qwen Local)
- **Приложение:** http://localhost:5130 или https://localhost:7130

---

## 📝 Заключение

**FinanceHelper** — это модерное, функциональное приложение для управления финансами с ИИ-поддержкой. Проект использует лучшие практики ASP.NET Core 9.0, включая:

- 🏗️ **Многослойная архитектура** (Controllers → Services → Data)
- 🔄 **Dependency Injection** и конфигурация через DI контейнер
- 💾 **Entity Framework Core** с миграциями
- 🔐 **ASP.NET Identity** для безопасности
- 📊 **Кэширование** для производительности
- 🤖 **Интеграция с локальной ИИ** без облака
- 🎨 **Blazor Server** для интерактивного UI
- ⚙️ **BackgroundServices** для автоматизации

Проект полностью готов к использованию и расширению!

---

**Создано:** 28 января 2026  
**Язык:** C# / .NET 9.0 / Blazor / PostgreSQL
