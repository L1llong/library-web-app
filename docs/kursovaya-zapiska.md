# Пояснительная записка курсовой работы

| Поле             | Значение                                       |
| ---------------- | ---------------------------------------------- |
| Дисциплина       | Б1.В.ДЭ.01.02.02                               |
| Студент / группа | Чу Хоанг Лонг, ТРИС-1-23                       |
| Тема             | АИС «БиблиоКонтроль» (Управление выдачей книг) |
| Руководитель     | Мартынов И.А.                                  |
| Год              | 2026/2027                                      |

---

## 1. Анализ и требования

- **Предметная область:** МБУК «Централизованная библиотечная система» г. Казани (филиал № 12). Автоматизация учёта выдачи книг читателям.
- **Роли:** Reader (читатель), Librarian (библиотекарь-исполнитель), Manager (заведующий филиалом).
- **Граница MVP:** создание заявки, назначение исполнителя, смена статуса, сохранение в PostgreSQL.
- **Ссылки:** `/docs/lab-01-requirements.md`, `/docs/project-proposal.md`.

**Три критерия приёмки:**
1. Читатель создаёт заявку → статус New, запись в БД.
2. Заведующий назначает библиотекаря → assigneeUserId записан.
3. Библиотекарь меняет статус на InProgress → статус обновлён.

## 2. Проектирование и архитектура

**Три узла:** Vue (:5173) → ASP.NET Core (:5000) → PostgreSQL (:5432).

**ER-диаграмма:** три сущности (Book, User, BookRequest), связи 1:N, CHECK статусов.

**REST API:**
- `GET /api/requests` — список
- `POST /api/requests` — создать
- `PATCH /api/requests/{id}/assignee` — назначить
- `PATCH /api/requests/{id}/status` — сменить статус

**Артефакты:** `/docs/data-model.md`, `/docs/api-contract.md`, `/docs/architecture.md`.

## 3. Клиентская часть (UI)

- **Стек:** Vue 3 + Vite, JavaScript, vue-router.
- **Экраны:** список заявок, создание заявки, вход.
- **Клиентская валидация:** длина title (5-80), description (10-500).
- **Состояния:** loading, empty, data, error.

**Артефакты:** `frontend/src/`, скрины в `docs/reports/screenshots/`.

## 4. Сервер и API

- **Контроллеры:** RequestsController, AuthController.
- **DTO:** CreateRequestRequest, RequestResponse, AssigneeRequest, StatusRequest.
- **Коды ответов:** 200, 201, 400, 401, 403, 404, 409.
- **Обработка исключений:** централизованная через UseExceptionHandler, формат RFC 7807 ProblemDetails.

**Артефакты:** `backend/Controllers/`, `backend/Services/`, `/docs/api-collection/`.

## 5. База данных

- **PostgreSQL 16+**, EF Core, миграции в Git.
- **3НФ:** справочник Book, ссылка bookId числом.
- **CHECK:** статусы IN ('New', 'InProgress', 'Closed', 'Cancelled').
- **Сохранность:** после рестарта API запись на месте.

**Артефакты:** `db/`, `backend/Migrations/`.

## 6. Безопасность и тестирование

- **Аутентификация:** JWT (Bearer), секреты в User Secrets.
- **Авторизация:** проверка ролей (Reader/Librarian/Manager) и владения (assigneeUserId).
- **Пароли:** хэширование через ASP.NET Identity PasswordHasher.
- **XSS:** текстовая интерполяция Vue (`{{ }}`), HTML экранируется.
- **CORS:** конкретный origin http://localhost:5173.

**Артефакты:** `docs/role-matrix.md`, скрины 401/403, `.gitignore`.

## 7. Поставка и вывод

- **README:** деплой-минимум (локальный контур).
- **Выполнено:** все три критерия ЛР1, безопасность, сохранность.
- **Известные ограничения:** см. `docs/known-defects.md`.
- **Запас под ВКР:** интеграция с федеральными системами, мобильное приложение, аналитика, рекомендательная система.

**Артефакты:** `README.md`, `docs/known-defects.md`.

---

## Приложение А. Таблица трассировки

| Критерий ЛР1 | Где в UI                  | Запрос API                        | Где в БД                       |
| ------------ | ------------------------- | --------------------------------- | ------------------------------ |
| 1. Создать   | RequestNew.vue            | POST /api/requests                | book_requests                  |
| 2. Назначить | RequestTable.vue (кнопка) | PATCH /api/requests/{id}/assignee | book_requests.assignee_user_id |
| 3. В работу  | RequestTable.vue (кнопка) | PATCH /api/requests/{id}/status   | book_requests.status           |

## Приложение Б. Словарь темы

| Смысл на курсе | У вас                                |
| -------------- | ------------------------------------ |
| Ticket         | BookRequest (Заявка на выдачу книги) |
| Site           | Book (Книга)                         |
| Диспетчер      | Reader (Читатель)                    |
| Инженер        | Librarian (Библиотекарь)             |
| Руководитель   | Manager (Заведующий)                 |