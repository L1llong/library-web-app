-- ============================================================
-- Учебные данные для АИС "БиблиоКонтроль"
-- ЛР9: пользователи, книги, заявки во всех 4 статусах
-- ============================================================

-- Повторный запуск: очищаем данные (таблицы остаются)
TRUNCATE book_requests RESTART IDENTITY CASCADE;
TRUNCATE books RESTART IDENTITY CASCADE;
TRUNCATE users RESTART IDENTITY CASCADE;


-- ------------------------------------------------------------
-- 1. Users (2 учебных учётки с хэшированными паролями)
-- ------------------------------------------------------------
INSERT INTO users (login, role, password_hash) VALUES
    ('dispatcher', 'Librarian', 'AQAAAAIAAYagAAAAEPfSzj7KbPhMCukg613HxOgeIpqkAOfZgr2DnLOd3Ki7EmXk+f02x4fvuDD35nfPxQ=='),
    ('engineer',   'Reader',    'AQAAAAIAAYagAAAAEFUpr1i2vr3y9hdohW+Z5K5PAEoE/toReLKdWTvlEM9RZA2oaE+xHOuHdml3oSJfrw==');

-- ------------------------------------------------------------
-- 2. Справочник книг (аналог "участков" из примера методички)
-- ------------------------------------------------------------
INSERT INTO books (title, author, isbn, year, genre, total_copies, available_copies) VALUES
    ('Война и мир',              'Л.Н. Толстой',     '978-5-17-090571-2', 1869, 'Роман',       10, 8),   -- id = 1
    ('Преступление и наказание', 'Ф.М. Достоевский', '978-5-389-07360-5', 1866, 'Роман',        5, 3),   -- id = 2
    ('Мастер и Маргарита',       'М.А. Булгаков',    '978-5-17-081540-6', 1967, 'Роман',        7, 7),   -- id = 3
    ('Тихий Дон',                'М.А. Шолохов',     '978-5-699-12345-6', 1940, 'Роман-эпопея', 4, 4);   -- id = 4

-- ------------------------------------------------------------
-- 3. Заявки во всех четырёх статусах
-- ------------------------------------------------------------

-- New: исполнитель ещё не назначен (assignee_user_id = NULL)
INSERT INTO book_requests (number, title, description, book_id, status, created_by_user_id, assignee_user_id, created_at, updated_at) VALUES
    ('REQ-2026-001', 'Выдача: Война и мир',
     'Нужна для курсовой по литературе XIX века',
     1, 'New', 1, NULL, NOW(), NOW());

-- InProgress: исполнитель ОБЯЗАТЕЛЬНО назначен (бизнес-правило из ЛР8)
INSERT INTO book_requests (number, title, description, book_id, status, created_by_user_id, assignee_user_id, created_at, updated_at) VALUES
    ('REQ-2026-002', 'Выдача: Преступление и наказание',
     'Для семинара по русской классике, срок до конца недели',
     2, 'InProgress', 2, 3, NOW(), NOW());

-- Closed: заявка выполнена, исполнитель был
INSERT INTO book_requests (number, title, description, book_id, status, created_by_user_id, assignee_user_id, created_at, updated_at) VALUES
    ('REQ-2026-003', 'Выдача: Мастер и Маргарита',
     'Читаю в рамках читательского клуба, верну в срок',
     3, 'Closed', 1, 3, NOW(), NOW());

-- Cancelled: читатель отменил сам, исполнитель мог не назначаться
INSERT INTO book_requests (number, title, description, book_id, status, created_by_user_id, assignee_user_id, created_at, updated_at) VALUES
    ('REQ-2026-004', 'Выдача: Тихий Дон',
     'Передумал, нашёл книгу в другом источнике',
     4, 'Cancelled', 2, NULL, NOW(), NOW());