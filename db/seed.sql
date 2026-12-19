-- ============================================================
-- Учебные данные для АИС "БиблиоКонтроль"
-- ============================================================

TRUNCATE book_requests, books, users, statuses, roles RESTART IDENTITY CASCADE;

INSERT INTO roles (code, name) VALUES
    ('Reader', 'Читатель'),
    ('Librarian', 'Библиотекарь'),
    ('Manager', 'Заведующий');

INSERT INTO statuses (code, name) VALUES
    ('New', 'Новая'),
    ('InProgress', 'В работе'),
    ('Closed', 'Закрыта'),
    ('Cancelled', 'Отменена');

INSERT INTO users (login, role_id, password_hash)
SELECT seed.login, roles.id, seed.password_hash
FROM (VALUES
    ('reader', 'Reader', 'AQAAAAIAAYagAAAAEPfSzj7KbPhMCukg613HxOgeIpqkAOfZgr2DnLOd3Ki7EmXk+f02x4fvuDD35nfPxQ=='),
    ('librarian', 'Librarian', 'AQAAAAIAAYagAAAAEPfSzj7KbPhMCukg613HxOgeIpqkAOfZgr2DnLOd3Ki7EmXk+f02x4fvuDD35nfPxQ=='),
    ('manager', 'Manager', 'AQAAAAIAAYagAAAAEPfSzj7KbPhMCukg613HxOgeIpqkAOfZgr2DnLOd3Ki7EmXk+f02x4fvuDD35nfPxQ==')
) AS seed(login, role_code, password_hash)
JOIN roles ON roles.code = seed.role_code;

INSERT INTO books (title, author, isbn, year, genre, total_copies, available_copies) VALUES
    ('Война и мир',              'Л.Н. Толстой',     '978-5-17-090571-2', 1869, 'Роман',       10, 8),
    ('Преступление и наказание', 'Ф.М. Достоевский', '978-5-389-07360-5', 1866, 'Роман',        5, 3),
    ('Мастер и Маргарита',       'М.А. Булгаков',    '978-5-17-081540-6', 1967, 'Роман',        7, 7),
    ('Тихий Дон',                'М.А. Шолохов',     '978-5-699-12345-6', 1940, 'Роман-эпопея', 4, 4);

INSERT INTO book_requests (number, title, description, book_id, status_id, created_by_user_id, assignee_user_id, created_at, updated_at)
SELECT seed.number, seed.title, seed.description, seed.book_id, statuses.id, seed.created_by_user_id, seed.assignee_user_id, NOW(), NOW()
FROM (VALUES
    ('REQ-2026-001', 'Выдача: Война и мир', 'Нужна для курсовой по литературе XIX века', 1, 'New', 1, NULL::integer),
    ('REQ-2026-002', 'Выдача: Преступление и наказание', 'Для семинара по русской классике', 2, 'InProgress', 1, 2),
    ('REQ-2026-003', 'Выдача: Мастер и Маргарита', 'Читаю в рамках читательского клуба', 3, 'Closed', 1, 2),
    ('REQ-2026-004', 'Выдача: Тихий Дон', 'Передумал, нашёл книгу в другом источнике', 4, 'Cancelled', 1, NULL::integer)
) AS seed(number, title, description, book_id, status_code, created_by_user_id, assignee_user_id)
JOIN statuses ON statuses.code = seed.status_code;
