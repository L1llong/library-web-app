-- ============================================================
-- Учебные данные для АИС "БиблиоКонтроль"
-- 3 роли по ТЗ: Reader (читатель), Librarian (библиотекарь), Manager (заведующий)
-- ============================================================

TRUNCATE book_requests RESTART IDENTITY CASCADE;
TRUNCATE books RESTART IDENTITY CASCADE;
TRUNCATE users RESTART IDENTITY CASCADE;

-- ------------------------------------------------------------
-- 1. Users (3 учебных учётки)
-- ------------------------------------------------------------
INSERT INTO users (login, role, password_hash) VALUES
    ('reader',     'Reader',    'AQAAAAIAAYagAAAAEPfSzj7KbPhMCukg613HxOgeIpqkAOfZgr2DnLOd3Ki7EmXk+f02x4fvuDD35nfPxQ=='),
    ('librarian',  'Librarian', 'AQAAAAIAAYagAAAAEPfSzj7KbPhMCukg613HxOgeIpqkAOfZgr2DnLOd3Ki7EmXk+f02x4fvuDD35nfPxQ=='),
    ('manager',    'Manager',   'AQAAAAIAAYagAAAAEPfSzj7KbPhMCukg613HxOgeIpqkAOfZgr2DnLOd3Ki7EmXk+f02x4fvuDD35nfPxQ==');

-- ------------------------------------------------------------
-- 2. Справочник книг
-- ------------------------------------------------------------
INSERT INTO books (title, author, isbn, year, genre, total_copies, available_copies) VALUES
    ('Война и мир',              'Л.Н. Толстой',     '978-5-17-090571-2', 1869, 'Роман',       10, 8),
    ('Преступление и наказание', 'Ф.М. Достоевский', '978-5-389-07360-5', 1866, 'Роман',        5, 3),
    ('Мастер и Маргарита',       'М.А. Булгаков',    '978-5-17-081540-6', 1967, 'Роман',        7, 7),
    ('Тихий Дон',                'М.А. Шолохов',     '978-5-699-12345-6', 1940, 'Роман-эпопея', 4, 4);

-- ------------------------------------------------------------
-- 3. Заявки во всех четырёх статусах
-- ------------------------------------------------------------

-- New: создана читателем (id=1), исполнитель не назначен
INSERT INTO book_requests (number, title, description, book_id, status, created_by_user_id, assignee_user_id, created_at, updated_at) VALUES
    ('REQ-2026-001', 'Выдача: Война и мир',
     'Нужна для курсовой по литературе XIX века',
     1, 'New', 1, NULL, NOW(), NOW());

-- InProgress: назначен библиотекарь (id=2), статус сменил он
INSERT INTO book_requests (number, title, description, book_id, status, created_by_user_id, assignee_user_id, created_at, updated_at) VALUES
    ('REQ-2026-002', 'Выдача: Преступление и наказание',
     'Для семинара по русской классике',
     2, 'InProgress', 1, 2, NOW(), NOW());

-- Closed: заявка выполнена библиотекарем
INSERT INTO book_requests (number, title, description, book_id, status, created_by_user_id, assignee_user_id, created_at, updated_at) VALUES
    ('REQ-2026-003', 'Выдача: Мастер и Маргарита',
     'Читаю в рамках читательского клуба',
     3, 'Closed', 1, 2, NOW(), NOW());

-- Cancelled: отменена заведующим
INSERT INTO book_requests (number, title, description, book_id, status, created_by_user_id, assignee_user_id, created_at, updated_at) VALUES
    ('REQ-2026-004', 'Выдача: Тихий Дон',
     'Передумал, нашёл книгу в другом источнике',
     4, 'Cancelled', 1, NULL, NOW(), NOW());