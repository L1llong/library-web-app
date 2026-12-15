# АИС «БиблиоКонтроль» (Управление выдачей книг)

## Общая информация
- **Тема:** Разработка информационной системы управления библиотекой с электронным каталогом, читателями и выдачей книг
- **Организация:** МБУК «Централизованная библиотечная система» г. Казани (филиал № 12)
- **Студент:** Чу Хоанг Лонг
- **Группа:** ТРИС-1-23

## Технологический стек
- **Frontend:** Vue 3 (Vite)
- **Backend:** ASP.NET Core 11.0 Web API
- **База данных:** PostgreSQL 16+ (EF Core)
- **Аутентификация:** JWT (Bearer Token)

## Предварительные требования
- PostgreSQL 16+ запущен локально (порт 5432)
- .NET 11 SDK
- Node.js 18+

## Учебные учётки

| Роль             | Логин        | Пароль      | Возможности                                                              |
| :--------------- | :----------- | :---------- | :----------------------------------------------------------------------- |
| **Библиотекарь** | `dispatcher` | `Passw0rd!` | Создание заявок, назначение исполнителей, управление всеми статусами     |
| **Читатель**     | `engineer`   | `Passw0rd!` | Просмотр заявок, изменение статуса ТОЛЬКО своих заявок (где он назначен) |

## Развёртывание

### 1. База данных

Создайте БД в PostgreSQL:

```
psql -U postgres -c "DROP DATABASE IF EXISTS bibliocontrol;"
psql -U postgres -c "CREATE DATABASE bibliocontrol;"
```

### 2. Backend

```
cd backend

# Настройка секретов (не коммитятся в Git)
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=bibliocontrol;Username=postgres;Password=ВАШ_ПАРОЛЬ"
dotnet user-secrets set "Jwt:Secret" "ThisIsAVeryLongSecretKeyForJWT2026LibraryWebApp!"

# Применение миграций и запуск
dotnet restore
dotnet ef database update

# Заполнение БД учебными данными (пользователи, книги, заявки)
psql -U postgres -d bibliocontrol -f ../db/seed.sql

dotnet run
```

API: http://localhost:5000  
Swagger: http://localhost:5000/swagger

### 3. Frontend

Создайте файл `frontend/.env` (он в `.gitignore`, не коммитится):

```
VITE_API_BASE_URL=http://localhost:5000
VITE_USE_MOCK=false
```

Затем:

```
cd frontend
npm install
npm run dev
```

UI: http://localhost:5173

## Проверочный сценарий

1. Открыть http://localhost:5173/login, войти как `dispatcher` / `Passw0rd!`.
2. Перейти на "Создать заявку", заполнить форму, нажать "Создать заявку".
3. Записать id из ответа (например, id=12, number=REQ-2026-012).
4. В DevTools → Network: POST /api/requests → 201, в теле ответа id=12.
5. В psql: `SELECT * FROM book_requests WHERE id = 12;` — та же запись.
6. Назначить исполнителя (Postman): PATCH /api/requests/12/assignee, body: `{"assigneeUserId": 2}`, Authorization: Bearer токен dispatcher.
7. Выйти, войти как `engineer` / `Passw0rd!`.
8. Сменить статус (Postman): PATCH /api/requests/12/status, body: `{"status": "InProgress"}`, Authorization: Bearer токен engineer.
9. Перезапустить backend (Ctrl+C, затем `dotnet run`) — запись сохраняется со статусом InProgress.

## Безопасность
- **Аутентификация:** JWT-токены в заголовке Authorization.
- **Авторизация:** Проверка ролей (Librarian/Reader) и владения объектом (assigneeUserId) на сервере.
- **Пароли:** Хэширование через ASP.NET Identity PasswordHasher. В БД хранится только хэш.
- **XSS:** Пользовательский контент выводится через текстовую интерполяцию Vue (`{{ }}`), HTML-теги экранируются.
- **CORS:** Разрешён конкретный origin http://localhost:5173.

## Обработка исключений
- Централизованная через `UseExceptionHandler` в Program.cs.
- Формат ответов: RFC 7807 ProblemDetails.
- Маппинг: NotFoundException → 404, BadRequestException → 400, ConflictException → 409.

## Известные ограничения
1. **D-01.** Кнопки "Назначить исполнителя" и "Сменить статус" отсутствуют в UI — операции выполняются через Postman/Swagger. Обход: PATCH /api/requests/{id}/assignee и PATCH /api/requests/{id}/status.
2. **D-02.** После создания заявки список не обновляется автоматически — нужно обновить страницу (F5).
3. **D-03.** Нет кнопки "Выйти" — нужно очистить localStorage вручную (DevTools → Application → Local storage → удалить ключ `token`).

## Документация проекта
- [Заявка на тему](./docs/project-proposal.md)
- [Требования (ЛР1)](./docs/lab-01-requirements.md)
- [Модель данных](./docs/data-model.md)
- [Контракт API](./docs/api-contract.md)
- [Матрица ролей и доступов](./docs/role-matrix.md)
- [Архитектура](./docs/architecture.md)
- [Чеклист приёмки](./docs/acceptance-check.md)
- [Известные дефекты](./docs/known-defects.md)
- [Чеклист предзащиты](./docs/predefense-check.md)
- [Курсовая записка](./docs/kursovaya-zapiska.md)
