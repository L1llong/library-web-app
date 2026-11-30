-- ============================================================
-- Схема PostgreSQL для АИС "БиблиоКонтроль"
-- ЛР9: справочник книг, пользователи, заявки на выдачу
-- ============================================================

-- Повторный запуск: удаляем старые таблицы в правильном порядке
-- (сначала зависимые, потом справочники)
DROP TABLE IF EXISTS book_requests CASCADE;
DROP TABLE IF EXISTS books CASCADE;
DROP TABLE IF EXISTS users CASCADE;

-- ------------------------------------------------------------
-- 1. Пользователи системы
-- ------------------------------------------------------------
CREATE TABLE users (
    id      integer PRIMARY KEY GENERATED ALWAYS AS IDENTITY,
    login   text NOT NULL UNIQUE,
    role    text NOT NULL CHECK (role IN ('Reader', 'Librarian', 'Admin'))
);

-- ------------------------------------------------------------
-- 2. Справочник книг (аналог "участка" из примера методички)
-- ------------------------------------------------------------
CREATE TABLE books (
    id                integer PRIMARY KEY GENERATED ALWAYS AS IDENTITY,
    title             text NOT NULL,
    author            text NOT NULL,
    isbn              text NOT NULL UNIQUE,
    year              integer NOT NULL,
    genre             text NOT NULL,
    total_copies      integer NOT NULL CHECK (total_copies >= 0),
    available_copies  integer NOT NULL CHECK (available_copies >= 0)
);

-- ------------------------------------------------------------
-- 3. Главный объект - заявка на выдачу книги
-- ------------------------------------------------------------
CREATE TABLE book_requests (
    id                  integer PRIMARY KEY GENERATED ALWAYS AS IDENTITY,
    number              text NOT NULL UNIQUE,
    title               text NOT NULL,
    description         text NOT NULL,
    book_id             integer NOT NULL REFERENCES books (id),
    status              text NOT NULL
                        CHECK (status IN ('New', 'InProgress', 'Closed', 'Cancelled')),
    created_by_user_id  integer NOT NULL REFERENCES users (id),
    assignee_user_id    integer NULL REFERENCES users (id),
    created_at          timestamptz NOT NULL DEFAULT now(),
    updated_at          timestamptz NOT NULL DEFAULT now()
);

-- ------------------------------------------------------------
-- 4. Индексы
-- ------------------------------------------------------------
-- Ускоряет фильтр списка заявок по статусу (частый запрос на экране "/")
CREATE INDEX book_requests_status_idx ON book_requests (status);

-- Ускоряет JOIN заявки с книгой и выборку заявок по конкретной книге
CREATE INDEX book_requests_book_id_idx ON book_requests (book_id);

-- Ускоряет сортировку по дате создания (ORDER BY created_at DESC)
CREATE INDEX book_requests_created_at_idx ON book_requests (created_at);