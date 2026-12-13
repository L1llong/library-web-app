# Чеклист приёмки ЛР12

## Стек
- Frontend: Vue 3 (Vite) на http://localhost:5173
- Backend: ASP.NET Core 11.0 на http://localhost:5000
- База данных: PostgreSQL 16 (бД bibliocontrol)

## Развёртывание

1. Запустить PostgreSQL.
2. Создать БД: `psql -U postgres -c "CREATE DATABASE bibliocontrol;"`
3. Применить миграции: `cd backend`
`dotnet ef database update`
4. Задать секреты:

`dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=bibliocontrol;Username=postgres;Password=ВАШ_ПАРОЛЬ"`\

`dotnet user-secrets set "Jwt:Secret" "ВАШ_ДЛИННЫЙ_СЕКРЕТ_МИНИМУМ_32_СИМВОЛА"`

5. Запустить backend: `dotnet run` (порт 5000).
6. Запустить frontend:
`cd frontend`
`npm install`
`npm run dev`
   (порт 5173).

## Учебные учётки

| Логин      | Пароль    | Роль      |
| ---------- | --------- | --------- |
| dispatcher | Passw0rd! | Librarian |
| engineer   | Passw0rd! | Reader    |

## Сценарий проверки

| Шаг | Действие                                           | Ожидаемый результат                    | Где смотреть                               |
| --- | -------------------------------------------------- | -------------------------------------- | ------------------------------------------ |
| 1   | Войти как dispatcher на /login                     | 200 OK, токен в localStorage           | Network → login                            |
| 2   | Создать заявку через /new                          | 201 Created, id=9                      | Network → requests                         |
| 3   | Увидеть заявку в списке                            | REQ-2026-009, статус New               | UI / список заявок                         |
| 4   | Проверить id в SQL                                 | id=9, status=New, created_by_user_id=1 | psql: SELECT FROM book_requests WHERE id=9 |
| 5   | Назначить engineer (id=2) через PATCH /9/assignee  | 200 OK, assigneeUserId=2               | Postman                                    |
| 6   | Войти как engineer                                 | 200 OK, токен в localStorage           | Network → login                            |
| 7   | Сменить статус на InProgress через PATCH /9/status | 200 OK, status=InProgress              | Postman                                    |
| 8   | Проверить в SQL                                    | status=InProgress, assignee_user_id=2  | psql                                       |
| 9   | Перезапустить API                                  | Запись сохраняется                     | UI после F5                                |

## Три критерия ЛР1

| Критерий          | Где проверять                        | Фактический результат                       |
| ----------------- | ------------------------------------ | ------------------------------------------- |
| Один id в UI      | Список заявок                        | REQ-2026-009 (id=9)                         |
| Один id в Network | POST /api/requests                   | 201, id=9 в теле ответа                     |
| Один id в SQL     | SELECT FROM book_requests WHERE id=9 | id=9, status=InProgress, assignee_user_id=2 |