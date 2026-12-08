# Отчёт по ЛР9: PostgreSQL и SQL

**Студент:** Чу Хоанг Лонг, группа ТРИС-1-23
**Проект:** АИС "БиблиоКонтроль" (МБУК "ЦБС" г. Казани)

---

## 1. Цель работы

Спроектировать схему PostgreSQL под проект: таблицы со связями (PK, FK),
ограничениями (CHECK, UNIQUE), индексами. Заполнить учебными данными и
выполнить обязательные запросы: фильтр, сортировку, JOIN, GROUP BY.
Подтвердить работу CHECK попыткой вставить недопустимый статус.

---

## 2. Дерево файлов
```
library-web-app/
├── db/
│   ├── schema.sql    # Таблицы, PK, FK, CHECK, индексы
│   ├── seed.sql      # Тестовые данные (4 статуса)
│   └── queries.sql   # 4 обязательных запроса + проверка CHECK
├── docs/
│   └── reports/
│       └── lab-09.md
└── README.md
```
---

## 3. Схема базы данных

### 3.1. Таблицы

| Таблица | Назначение |
|---------|-----------|
| `users` | Пользователи системы (Reader, Librarian, Admin) |
| `books` | Справочник книг (аналог "участка" из примера методички) |
| `book_requests` | Главный объект — заявка на выдачу книги |

### 3.2. Ключи и связи

- **PK:** `id` во всех таблицах (`GENERATED ALWAYS AS IDENTITY`)
- **FK:** `book_requests.book_id → books.id`, `book_requests.created_by_user_id → users.id`, `book_requests.assignee_user_id → users.id`
- **UNIQUE:** `users.login`, `books.isbn`, `book_requests.number`
- **CHECK:** `status IN ('New','InProgress','Closed','Cancelled')`, `role IN ('Reader','Librarian','Admin')`, `total_copies >= 0`, `available_copies >= 0`

### 3.3. Индексы

| Индекс | Поле | Зачем |
|--------|------|-------|
| `book_requests_status_idx` | `status` | Ускоряет фильтр списка заявок по статусу (экран "/") |
| `book_requests_book_id_idx` | `book_id` | Ускоряет JOIN с книгой и выборку заявок по книге |
| `book_requests_created_at_idx` | `created_at` | Ускоряет сортировку по дате (ORDER BY created_at DESC) |

---

## 4. Результаты выполнения запросов

### 4.1. Фильтр и сортировка

```
SELECT number, title, status, created_at
FROM book_requests
WHERE status = 'New'
ORDER BY created_at DESC;
```
Результат: 1 строка — REQ-2026-001 со статусом New.

### 4.2. JOIN с названием книги
```
SELECT br.number, br.title, b.title AS book_name, br.status
FROM book_requests AS br
JOIN books AS b ON b.id = br.book_id
ORDER BY br.created_at DESC;
```
Результат: 4 строки, в колонке book_name — названия книг ("Война и мир",
"Тихий Дон" и т.д.), а не только book_id.

### 4.3. GROUP BY по статусам
```
SELECT status, COUNT(*) AS count
FROM book_requests
GROUP BY status
ORDER BY status;
```
Результат: 4 группы (Cancelled, Closed, InProgress, New) — по 1 заявке.

### 4.4. Проверка CHECK
```
INSERT INTO book_requests (... status ...) VALUES (..., 'Done', ...);
```
Результат: ошибка violates check constraint "book_requests_status_check".
Статус Done отклонён базой, в таблице остались только согласованные значения.