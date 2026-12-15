# Отчёт по лабораторной работе № 13: Предзащита

| Поле         | Значение                                       |
| ------------ | ---------------------------------------------- |
| Дисциплина   | Б1.В.ДЭ.01.02.02 · РИС и Web                   |
| Студент      | Чу Хоанг Лонг                                  |
| Группа       | ТРИС-1-23                                      |
| Дата         | 26.12.2026                                     |
| № ЛР         | 13                                             |
| Тема работы  | Предзащита курсового проекта                   |
| Тема проекта | АИС «БиблиоКонтроль» (Управление выдачей книг) |

---

## 1. Цель

Подготовить проект к защите: устранить дефекты запуска и несоответствия ТЗ, добавить кнопки действий в UI (Issue 12.3), провести демо на 7 минут, оформить записку со ссылками на реальные файлы репозитория. Новых больших функций не добавляем.

---

## 2. Что сделали

1. Проверили запуск по README на чистом клоне (папка `library-test`), нашли и устранили дефекты запуска:
   - **D-02** — в README отсутствовал `dotnet restore`, чистый клон не собирался (error NETSDK1004)
   - **D-03** — в README отсутствовал шаг применения `db/seed.sql`, после миграций таблица users пустая
2. Исправили несоответствие ролей ТЗ (**D-12**): добавлена третья роль `Manager` в `db/seed.sql`, обновлены проверки ролей в `backend/Controllers/RequestsController.cs`, переписан `docs/role-matrix.md`.
3. Устранили дыру в безопасности (**D-11**): в методе `Assign` не было проверки роли, исполнитель мог назначать сам себя. Добавлена проверка `if (userRole != "Manager") return Forbid()`.
4. Реализовали Issue 12.3 (**D-04**): добавлены кнопки "Назначить исполнителя" и "Сменить статус" в UI с фильтрацией по ролям и обновлением строки без F5.
5. Добавили кнопку "Выйти" (**D-06**) в `frontend/src/components/AppHeader.vue` с очисткой localStorage.
6. Создали документы для предзащиты: `docs/predefense-check.md`, `docs/kursovaya-zapiska.md`, `docs/reports/lab-13.md`.
7. Обновили `README.md` под трёхролевую модель и полный сценарий развёртывания.

**Пути к файлам в репозитории:**
- `README.md`
- `backend/Controllers/RequestsController.cs`
- `backend/Program.cs`
- `db/seed.sql`
- `docs/role-matrix.md`
- `docs/known-defects.md`
- `docs/predefense-check.md`
- `docs/kursovaya-zapiska.md`
- `frontend/src/api/requests.js`
- `frontend/src/components/RequestTable.vue`
- `frontend/src/components/AppHeader.vue`
- `frontend/src/pages/RequestList.vue`

---

## 3. Доказательство успеха

### 3.1. Развёртывание по README на чистом клоне

Сосед (вторая копия проекта в `C:\Users\longm\Documents\library-test\library-web-app`) прошёл все шаги README:

| Шаг | Команда                                                     | Результат                               |
| --- | ----------------------------------------------------------- | --------------------------------------- |
| 1   | `psql -U postgres -c "CREATE DATABASE bibliocontrol;"`      | ок                                      |
| 2   | `dotnet restore`                                            | ок                                      |
| 3   | `dotnet user-secrets set "ConnectionStrings:Default" "..."` | ок                                      |
| 4   | `dotnet user-secrets set "Jwt:Secret" "..."`                | ок                                      |
| 5   | `dotnet ef database update`                                 | применено 5 миграций                    |
| 6   | `psql -U postgres -d bibliocontrol -f ../db/seed.sql`       | 3 пользователя, 4 книги, 4 заявки       |
| 7   | `dotnet run`                                                | Now listening on: http://localhost:5000 |
| 8   | `npm install && npm run dev`                                | UI на http://localhost:5173             |

### 3.2. Три критерия ЛР1 (один id=5, сквозной сценарий)

| Критерий  | UI                                      | Network                                                                     | SQL                                                          | Результат |
| --------- | --------------------------------------- | --------------------------------------------------------------------------- | ------------------------------------------------------------ | --------- |
| Создать   | reader вошёл, заполнил форму            | POST /api/requests → 201, `{"id":5,"number":"REQ-2026-005","status":"New"}` | `SELECT * FROM book_requests WHERE id=5;` — запись на месте  | ок        |
| Назначить | manager видит кнопку "Назначить"        | PATCH /api/requests/5/assignee → 200, `assigneeUserId:2`                    | `SELECT assignee_user_id FROM book_requests WHERE id=5;` — 2 | ок        |
| В работу  | librarian видит кнопку "Сменить статус" | PATCH /api/requests/5/status → 200, `status:"InProgress"`                   | `SELECT status FROM book_requests WHERE id=5;` — InProgress  | ок        |

### 3.3. Сохранность после рестарта

Остановили backend (Ctrl+C), запустили снова `dotnet run`, обновили страницу — заявка id=5 на месте со статусом InProgress и assignee_user_id=2. Данные в PostgreSQL, не в памяти.

### 3.4. Централизованная обработка исключений (Issue 4.3)

Через `UseExceptionHandler` в `Program.cs` все кастомные исключения маппятся на RFC 7807 ProblemDetails:

```
GET /api/requests/99999 → 404
{
  "title": "Ресурс не найден",
  "status": 404,
  "detail": "Заявка с id=99999 не найдена",
  "instance": "GET /api/requests/99999",
  "traceId": "0H..."
}
```

---

## 4. Доказательство ошибки / отказа

| Что сделали неверно                              | Ожидали                                  | Факт                                                     |
| ------------------------------------------------ | ---------------------------------------- | -------------------------------------------------------- |
| GET /api/requests без токена                     | 401 Unauthorized                         | 401, редирект на /login?reason=auth                      |
| POST /api/requests с токеном manager             | 403 Forbidden                            | 403 (Manager не создаёт заявки по ТЗ)                    |
| PATCH /assignee с токеном reader                 | 403 Forbidden                            | 403 (Reader не назначает по ТЗ)                          |
| PATCH /assignee с токеном librarian              | 403 Forbidden                            | 403 (Librarian не назначает по ТЗ)                       |
| PATCH /status чужой заявки с токеном librarian   | 403 Forbidden                            | 403 (assigneeUserId != userId)                           |
| PATCH /status с недопустимым значением           | 400 Bad Request                          | 400, detail: "Недопустимый статус: Xyz"                  |
| PATCH /status InProgress без assignee            | 409 Conflict                             | 409, detail: "Нельзя перевести в работу без исполнителя" |
| POST /api/requests с title="ab"                  | 400 + сообщение валидации                | 400, errors.Title: "min length 5"                        |
| XSS: description=`<script>alert('XSS')</script>` | alert не всплывает, текст виден как есть | экранирование Vue работает                               |

---

## 5. Что осталось на следующую работу

1. **D-05** — после создания заявки список не обновляется автоматически (нужен F5 или реактивный store).
2. **D-07** — в таблице не отображается технический id (только human-readable number).
3. **D-09** — при возврате статуса в New исполнитель не сбрасывается (assigneeUserId остаётся).
4. **UX:** вместо числового поля `bookId` нужен выпадающий список книг через GET /api/books.
5. **Запас под ВКР:** аналитика, интеграция с Госуслугами, мобильное приложение, рекомендательная система.

---

## 6. Запуск

Команды для развёртывания стенда с нуля (те же, что в README):

```
# 1. База данных
psql -U postgres -c "CREATE DATABASE bibliocontrol;"

# 2. Backend
cd backend
dotnet restore
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=bibliocontrol;Username=postgres;Password=ВАШ_ПАРОЛЬ_POSTGRES"
dotnet user-secrets set "Jwt:Secret" "ThisIsAVeryLongSecretKeyForJWT2026LibraryWebApp!"
dotnet ef database update
psql -U postgres -d bibliocontrol -f ../db/seed.sql
dotnet run

# 3. Frontend (в отдельном терминале)
cd frontend
# создать .env с VITE_API_BASE_URL=http://localhost:5000 и VITE_USE_MOCK=false
npm install
npm run dev
```

Секреты и пароли БД в репозиторий не пишутся (User Secrets, `.env` в `.gitignore`).

---

## 7. Демо на 7 минут (тайминг)

| Время     | Что показываем                                                                                                                                     |
| --------- | -------------------------------------------------------------------------------------------------------------------------------------------------- |
| 0:00-0:30 | Контекст: заказчик МБУК ЦБС г. Казани, главный объект — заявка на выдачу книги, сценарий: reader создаёт → manager назначает → librarian исполняет |
| 0:30-1:30 | Вход как reader, создание заявки через UI, Network показывает 201 и id                                                                             |
| 1:30-2:00 | psql: `SELECT * FROM book_requests WHERE id=...` — тот же id                                                                                       |
| 2:00-2:30 | Выход, вход как manager, кнопка "Назначить", выбор librarian                                                                                       |
| 2:30-3:00 | Network: PATCH /assignee → 200                                                                                                                     |
| 3:00-3:30 | Выход, вход как librarian, кнопка "Сменить статус" на своей заявке                                                                                 |
| 3:30-4:30 | Network: PATCH /status → 200, SQL показывает InProgress                                                                                            |
| 4:30-5:00 | Без токена GET /api/requests → 401                                                                                                                 |
| 5:00-5:30 | Reader пытается назначить → 403                                                                                                                    |
| 5:30-6:30 | Рестарт backend, заявка на месте                                                                                                                   |
| 6:30-7:00 | Известное ограничение: нет выпадающего списка книг, только числовой ID. Вопросы.                                                                   |

---

## 8. Вывод

Стенд развёртывается по README на чистом клоне. Три критерия ЛР1 выполняются сквозным сценарием с одним id в UI, Network и SQL. Матрица ролей соответствует ТЗ (Reader/Librarian/Manager). Безопасность проверена: 401 без токена, 403 на чужие действия. Данные сохраняются после рестарта. Демо укладывается в 7 минут.

Не вошло в семестр (осознанно, запас под ВКР): справочник книг через API, аналитика, интеграция с внешними системами.

