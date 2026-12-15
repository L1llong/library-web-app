# Чеклист предзащиты ЛР13

**Студент:** Чу Хоанг Лонг, группа ТРИС-1-23
**Дата:** 26.12.2026

---

## 1. Развёртывание по README

- [ ] Сосед клонировал репозиторий
- [ ] `psql -U postgres -c "CREATE DATABASE bibliocontrol;"`
- [ ] `cd backend && dotnet restore`
- [ ] `dotnet user-secrets set "ConnectionStrings:Default" "..."`
- [ ] `dotnet user-secrets set "Jwt:Secret" "..."`
- [ ] `dotnet ef database update`
- [ ] `psql -U postgres -d bibliocontrol -f ../db/seed.sql`
- [ ] `dotnet run` → Swagger открывается
- [ ] `cd frontend && npm install && npm run dev` → UI открывается

## 2. Три критерия ЛР1

### Критерий 1: Создать
- [ ] Войти как `reader` / `Passw0rd!`
- [ ] Создать заявку через UI
- [ ] Записать id (например, id=7)
- [ ] Network: POST → 201, в теле id=7
- [ ] SQL: `SELECT * FROM book_requests WHERE id = 7;` — та же запись, статус New

### Критерий 2: Назначить
- [ ] Войти как `manager` / `Passw0rd!` (или через Postman)
- [ ] Назначить librarian (id=2) на заявку id=7
- [ ] Network: PATCH /assignee → 200, assigneeUserId=2
- [ ] SQL: `SELECT assignee_user_id FROM book_requests WHERE id = 7;` — 2

### Критерий 3: В работу
- [ ] Войти как `librarian` / `Passw0rd!`
- [ ] Сменить статус заявки id=7 на InProgress
- [ ] Network: PATCH /status → 200, status=InProgress
- [ ] SQL: `SELECT status FROM book_requests WHERE id = 7;` — InProgress

## 3. Безопасность

- [ ] GET /api/requests без токена → 401
- [ ] POST /api/requests с токеном manager → 403
- [ ] PATCH /assignee с токеном reader → 403
- [ ] PATCH /status чужой заявки с токеном librarian → 403

## 4. Сохранность после рестарта

- [ ] Остановить backend (Ctrl+C)
- [ ] Запустить снова: `dotnet run`
- [ ] Проверить: заявка id=7 на месте, статус InProgress

## 5. Демо на 7 минут

- [ ] 0:00-0:30: контекст (заказчик, объект, сценарий)
- [ ] 0:30-4:30: основной путь (создание → назначение → статус)
- [ ] 4:30-6:30: безопасность (401/403) и сохранность (рестарт)
- [ ] 6:30-7:00: завершение (один известный предел, вопросы)

## 6. Документы

- [ ] README.md актуален
- [ ] docs/role-matrix.md соответствует реализации
- [ ] docs/known-defects.md содержит карточки дефектов
- [ ] docs/kursovaya-zapiska.md заполнен
- [ ] docs/reports/lab-13.md создан