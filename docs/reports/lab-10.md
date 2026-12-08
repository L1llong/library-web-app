# ЛР10: Entity Framework Core и PostgreSQL

## Цель работы

Перевести хранение данных заявок из оперативной памяти сервера в реляционную базу данных PostgreSQL через ORM Entity Framework Core. Доказать, что данные переживают перезапуск API-сервера (рестарт-тест).

## Ход работы

### 1. Подготовка окружения

- Установлен PostgreSQL 19 на Windows.
- Создана база `bibliocontrol`: `psql -U postgres -c "CREATE DATABASE bibliocontrol;"`.
- Строка подключения сохранена в user-secrets (не в Git):
`dotnet user-secrets set "ConnectionStrings:Default" `
`"Host=localhost;Port=5432;Database=bibliocontrol;Username=postgres;Password="`


### 2. Установка пакетов EF Core

```
dotnet add package Microsoft.EntityFrameworkCore
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL
dotnet add package EFCore.NamingConventions
dotnet tool install --global dotnet-ef
```

### 3. Создание моделей
Созданы файлы в backend/Models/:

- User.cs - поля Id, Login, Role.
- Book.cs - поля Id, Title, Author, Isbn, Year, Genre, TotalCopies, AvailableCopies.
- Request.cs - поля Id, Number, Title, Description, BookId, Status, CreatedByUserId, AssigneeUserId, CreatedAt, UpdatedAt + навигационные свойства Book?, CreatedByUser?, AssigneeUser?.
  
### 4. Создание AppDbContext
Файл `backend/Data/AppDbContext.cs` содержит `DbSet<User>`, `DbSet<Book>`, `DbSet<Request>` и конфигурацию в OnModelCreating (таблицы, ключи, индексы, связи).

### 5. Регистрация в Program.cs

```
builder.Services.AddDbContext<AppDbContext>(options =>
    options
        .UseNpgsql(builder.Configuration.GetConnectionString("Default"))
        .UseSnakeCaseNamingConvention());

builder.Services.AddScoped<IRequestService, RequestService>();
```

Использован UseSnakeCaseNamingConvention() для согласования имён колонок с schema.sql из ЛР9 (snake_case вместо PascalCase). Регистрация сервиса изменена с AddSingleton на AddScoped, так как DbContext имеет время жизни Scoped.

### 6. Создание и применение миграции

`dotnet ef migrations add InitialCreate`

`dotnet ef database update`

В БД созданы таблицы users, books, book_requests и служебная `__ef_migrations_history.`

### 7. Применение seed
Обновлён db/seed.sql: добавлены колонки created_at и updated_at в INSERT-ы в book_requests (иначе база отвергала бы NULL для NOT NULL колонок).

`psql -U postgres -d bibliocontrol -f db/seed.sql`

Результат: 4 заявки в статусах New, InProgress, Closed, Cancelled.

### 8. Переписывание RequestService

Заменено:
```
private readonly List<Request> _requests = new();
private int _nextId = 1;
```

На:

```
private readonly AppDbContext _db;

public RequestService(AppDbContext db)
{
    _db = db;
}
```

Каждый метод теперь заканчивается _db.SaveChanges() - это реальный INSERT/UPDATE в PostgreSQL.

### 9. Рестарт-тест
- Создана заявка через POST /api/requests — получен ответ 201 с id: 5, number: "REQ-2026-005".
- Сервер остановлен (Ctrl+C).
- Сервер запущен снова (dotnet run).
- GET /api/requests вернул 5 заявок, включая созданную — данные сохранились в БД.