# АИС «БиблиоКонтроль» (Управление выдачей книг)

## Общая информация
- **Тема:** Разработка информационной системы управления библиотекой с электронным каталогом, читателями и выдачей книг
- **Организация:** МБУК «Централизованная библиотечная система» г. Казани (филиал № 12)
- **Студент:** Чу Хоанг Лонг
- **Группа:** ТРИС-1-23
- **Статус темы:** 

## Технологический стек
- **Frontend:** Vue 3
- **Backend:** ASP.NET Core
- **База данных:** PostgreSQL

## Связанные документы
- [Заявка на тему (Project Proposal)](./docs/project-proposal.md)
- [Требования к системе (Requirements)](./docs/lab-01-requirements.md)
- [Архитектура](./docs/architecture.md)
- [Модель данных](./docs/data-model.md)
- [Контракт API](./docs/api-contract.md)
- [Матрица соответствия требований](./docs/requirements-matrix.md)

## Запуск фронтенда (ЛР3)

Нужен Node.js LTS.

```
cd frontend
npm install
npm run dev
```

## Backend (ASP.NET Core Web API)

### Запуск

```
cd backend
dotnet restore
dotnet run
```

- API: `http://localhost:5000`
- Swagger (список адресов с кнопкой «Try it out», работает в режиме Development): `http://localhost:5000/swagger`
- Проверка живости: `http://localhost:5000/health` - ответ `ok`
- Сведения о приложении: `http://localhost:5000/info` - имя, среда, версия

Ограничения ЛР7:

- данные записей пока в памяти, после перезапуска сервера пропадут;
- `/health` проверяет только, что процесс сервера жив. Он не принимает данные записи и не доказывает, что создание записи работает;
- `GET /api/bookings` пока всегда отвечает пустым списком `[]`. Настоящее создание записи (`POST /api/bookings`) и проверка полей появятся в ЛР8;
- клиент Vue к серверу ещё не подключён (по-прежнему работает на mock), стыковка - в ЛР12.

## База данных (PostgreSQL)

### Установка и запуск

1. Установить PostgreSQL (рекомендуется Postgres.app на macOS).
2. Запустить сервер, создать учебную базу:
   ```
   psql -d postgres -c "CREATE DATABASE bibliocontrol;"
   ```
3. Применить схему и заполнить данными:
```
   psql -d bibliocontrol -f db/schema.sql
   psql -d bibliocontrol -f db/seed.sql
```
4. Выполнить учебные запросы:
```
   psql -d bibliocontrol -f db/queries.sql
```

## ЛР10: EF Core и PostgreSQL

### Что изменилось

- Данные заявок теперь хранятся в PostgreSQL через Entity Framework Core, а не в памяти сервера.
- Созданы модели `User`, `Book`, `Request` в `backend/Models/`.
- Создан `AppDbContext` в `backend/Data/` с настройкой snake_case через `EFCore.NamingConventions`.
- Добавлена миграция `InitialCreate` в `backend/Migrations/`.
- Сервис `RequestService` переписан с `List<Request>` на `AppDbContext` — все операции идут в БД.
- Регистрация сервиса изменена с `AddSingleton` на `AddScoped` (методичка §5).
- Обновлён `db/seed.sql`: добавлены колонки `created_at` и `updated_at` в `book_requests`.

### Установка и запуск

1. Установить PostgreSQL 19 (рекомендуется Postgres.app на macOS).
2. Создать учебную базу: `psql -U postgres -c "CREATE DATABASE bibliocontrol;"`
3. Настроить строку подключения через user-secrets:
`
cd backend
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=bibliocontrol;Username=postgres;Password="
`
4. Установить пакеты EF Core:
`
dotnet add package Microsoft.EntityFrameworkCore
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL
dotnet add package EFCore.NamingConventions
`

5. Установить dotnet-ef:
`
dotnet tool install --global dotnet-ef
`

6. Создать и применить миграцию:
`
dotnet ef migrations add InitialCreate
dotnet ef database update
`

7. Применить seed:
`
psql -U postgres -d bibliocontrol -f db/seed.sql
`

8. Запустить API:
`
cd backend
`
`
dotnet run
`

9. Открыть Swagger: http://localhost:5000/swagger

### Рестарт-тест

1. Создать заявку через POST /api/requests.
2. Остановить сервер (Ctrl+C).
3. Запустить снова: `dotnet run`.
4. Вызвать GET /api/requests - заявка должна быть на месте.

Данные сохраняются в PostgreSQL и переживают перезапуск сервера.