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

| Роль             | Логин       | Пароль      | Возможности                                         |
| :--------------- | :---------- | :---------- | :-------------------------------------------------- |
| **Читатель**     | `reader`    | `Passw0rd!` | Создание заявок на книги                            |
| **Библиотекарь** | `librarian` | `Passw0rd!` | Смена статуса только своих назначенных заявок       |
| **Заведующий**   | `manager`   | `Passw0rd!` | Назначение исполнителей, смена статуса любых заявок |

## Развёртывание

### 1. База данных

Создайте БД в PostgreSQL:

```
psql -U postgres -c "CREATE DATABASE bibliocontrol;"
```

### 2. Backend

```
cd backend

# Восстановление NuGet-пакетов (обязательно при первом запуске)
dotnet restore

# Настройка секретов (не коммитятся в Git)
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=bibliocontrol;Username=postgres;Password=ВАШ_ПАРОЛЬ_POSTGRES"
dotnet user-secrets set "Jwt:Secret" "ThisIsAVeryLongSecretKeyForJWT2026LibraryWebApp!"

# Применение миграций и запуск
dotnet ef database update

# Заполнение БД учебными данными (пользователи, книги, заявки)
psql -U postgres -d bibliocontrol -f ../db/seed.sql

dotnet run
```

API: http://localhost:5000  
Swagger: http://localhost:5000/swagger

### 3. Frontend

Создайте файл `frontend/.env` со следующим содержимым (файл в `.gitignore`, не коммитится):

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

Вход теперь тоже идёт через `VITE_API_BASE_URL` (адрес больше не зашит в код), поэтому файл `frontend/.env` обязателен. Подсказка с учебными учётками на странице входа видна только в `npm run dev`. Цветовая палитра переключается кружками в шапке; подробности — в [docs/ui-changelog.md](docs/ui-changelog.md).

## Проверочный сценарий (по ТЗ: Reader → Manager → Librarian)

### Шаг 1. Читатель создаёт заявку

1. Открыть http://localhost:5173/login, войти как `reader` / `Passw0rd!`.
2. Перейти на "Создать заявку", заполнить форму, нажать "Создать заявку".
3. Записать id из ответа (например, id=5, number=REQ-2026-005).
4. В DevTools → Network: POST /api/requests → 201, в теле ответа id=5.
5. В psql: `SELECT * FROM book_requests WHERE id = 5;` — та же запись, статус New, created_by_user_id=1 (reader).

### Шаг 2. Заведующий назначает исполнителя (через Postman)

1. Получить токен manager:
   ```
   POST http://localhost:5000/api/auth/login
   {"login": "manager", "password": "Passw0rd!"}
   ```
2. Назначить библиотекаря (id=2) на заявку id=5:
   ```
   PATCH http://localhost:5000/api/requests/5/assignee
   Authorization: Bearer <токен manager>
   Content-Type: application/json
   {"assigneeUserId": 2}
   ```
3. Ожидаемо: 200 OK, в ответе assigneeUserId=2.
4. В psql: `SELECT id, assignee_user_id FROM book_requests WHERE id = 5;` — assignee_user_id=2.

### Шаг 3. Библиотекарь меняет статус (через Postman)

1. Получить токен librarian:
   ```
   POST http://localhost:5000/api/auth/login
   {"login": "librarian", "password": "Passw0rd!"}
   ```
2. Сменить статус заявки id=5 на InProgress:
   ```
   PATCH http://localhost:5000/api/requests/5/status
   Authorization: Bearer <токен librarian>
   Content-Type: application/json
   {"status": "InProgress"}
   ```
3. Ожидаемо: 200 OK, в ответе status=InProgress.
4. В psql: `SELECT id, status, assignee_user_id FROM book_requests WHERE id = 5;` — статус InProgress, assignee_user_id=2.

### Шаг 4. Сохранность после рестарта

1. Остановить backend (Ctrl+C).
2. Запустить снова: `dotnet run`.
3. В psql: `SELECT id, status, assignee_user_id FROM book_requests WHERE id = 5;` — запись на месте, статус InProgress.

### Шаг 5. Проверка безопасности

| Сценарий                                       | Ожидаемый результат |
| ---------------------------------------------- | ------------------- |
| GET /api/requests без токена                   | 401 Unauthorized    |
| POST /api/requests с токеном manager           | 403 Forbidden       |
| PATCH /assignee с токеном reader               | 403 Forbidden       |
| PATCH /assignee с токеном librarian            | 403 Forbidden       |
| PATCH /status чужой заявки с токеном librarian | 403 Forbidden       |
| PATCH /status своей заявки с токеном librarian | 200 OK              |

## Безопасность
- **Аутентификация:** JWT-токены в заголовке Authorization.
- **Авторизация:** Проверка ролей (Reader/Librarian/Manager) и владения объектом (assigneeUserId) на сервере.
- **Пароли:** Хэширование через ASP.NET Identity PasswordHasher. В БД хранится только хэш.
- **XSS:** Пользовательский контент выводится через текстовую интерполяцию Vue (`{{ }}`), HTML-теги экранируются.
- **CORS:** Разрешён конкретный origin http://localhost:5173.

## Обработка исключений
- Централизованная через `UseExceptionHandler` в Program.cs.
- Формат ответов: RFC 7807 ProblemDetails.
- Маппинг: NotFoundException → 404, BadRequestException → 400, ConflictException → 409.

## Матрица ролей (кратко)

| Действие                    | Reader | Librarian | Manager |
| --------------------------- | :----: | :-------: | :-----: |
| Создать заявку              |   ДА   |    ДА     |   НЕТ   |
| Назначить исполнителя       |  НЕТ   |    НЕТ    |   ДА    |
| Сменить статус своей заявки |  НЕТ   |    ДА     |   ДА    |
| Сменить статус чужой заявки |  НЕТ   |    НЕТ    |   ДА    |

Полная матрица: `docs/role-matrix.md`.

## Известные ограничения
1. **D-04.** Кнопки "Назначить исполнителя" и "Сменить статус" отсутствуют в UI — операции выполняются через Postman/Swagger. Обход: PATCH /api/requests/{id}/assignee и PATCH /api/requests/{id}/status.
2. **D-05.** После создания заявки список не обновляется автоматически — нужно обновить страницу (F5).
3. **D-06.** Нет кнопки "Выйти" — нужно очистить localStorage вручную (DevTools → Application → Local storage → удалить ключ `token`).
4. **D-07.** В таблице списка заявок не отображается технический id (только human-readable number). Для демонстрации "одного id" приходится открывать Network или SQL.
5. **D-08.** Кириллица в описании заявки отображается как "?????" в PowerShell (проблема кодировки терминала, в браузере и pgAdmin корректно).

Полный список дефектов с карточками: `docs/known-defects.md`.

## Документация проекта
- [Заявка на тему](./docs/project-proposal.md)
- [Требования (ЛР1)](./docs/lab-01-requirements.md)
- [Модель данных](./docs/data-model.md)
- [Контракт API](./docs/api-contract.md)
- [Матрица ролей и доступов](./docs/role-matrix.md)
- [Архитектура](./docs/architecture.md)
- [Чеклист приёмки ЛР12](./docs/acceptance-check.md)
- [Известные дефекты](./docs/known-defects.md)
- [Чеклист предзащиты](./docs/predefense-check.md)
- [Курсовая записка](./docs/kursovaya-zapiska.md)
- [Отчёт ЛР11](./docs/reports/lab-11.md)
- [Отчёт ЛР12](./docs/reports/lab-12.md)
- [Отчёт ЛР13](./docs/reports/lab-13.md)