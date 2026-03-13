# TestExam .NET 9 Web API

Короткое учебное Web API для экзамена: PostgreSQL, EF Core, Swagger, DI.

Требования:
- .NET 9
- PostgreSQL (локально)
- Открытый API (без аутентификации)
- Swagger UI
- Dependency Injection для сервисов

Как запустить локально:

1. Установите .NET 9 SDK (если ещё не установлен).

2. Обновите строку подключения в `appsettings.json`:

```bash
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=5432;Database=testexam;Username=postgres;Password=changeme"
}
```

3. В каталоге проекта запустите восстановление пакетов:

```bash
dotnet restore
```

4. Установите инструмент EF если нужно (опционально):

```bash
dotnet tool install --global dotnet-ef
```

5. Создайте базу данных и миграции (если хотите вручную):

```bash
dotnet ef migrations add Initial -o Data/Migrations
dotnet ef database update
```

6. Запустите проект:

```bash
dotnet run --project TestExam.Api.csproj
```

7. Откройте Swagger UI: `https://localhost:5001/swagger` (адрес может отличаться).

API:
- `GET /api/exams` - список (фильтр `title`, пагинация `page`, `pageSize`)
- `GET /api/exams/{id}` - детально
- `POST /api/exams` - создать
- `PUT /api/exams/{id}` - обновить
- `DELETE /api/exams/{id}` - удалить

Примечания:
- Проект автоматически пытается применить миграции при старте, но рекомендуется запускать `dotnet ef database update` вручную.
