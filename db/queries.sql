-- ============================================================
-- Обязательные запросы для АИС "БиблиоКонтроль"
-- ЛР9: фильтр, сортировка, JOIN, GROUP BY, проверка CHECK
-- ============================================================

\echo '=== 1. Фильтр и сортировка: новые заявки по дате ==='
SELECT number, title, status, created_at
FROM book_requests
WHERE status = 'New'
ORDER BY created_at DESC;

\echo '=== 2. JOIN: заявки с названием книги ==='
SELECT br.number, br.title, b.title AS book_name, br.status
FROM book_requests AS br
JOIN books AS b ON b.id = br.book_id
ORDER BY br.created_at DESC;

\echo '=== 3. GROUP BY: количество заявок по статусам ==='
SELECT status, COUNT(*) AS count
FROM book_requests
GROUP BY status
ORDER BY status;

\echo '=== 4. Проверка CHECK: попытка вставить недопустимый статус ==='
INSERT INTO book_requests (number, title, description, book_id, status, created_by_user_id, assignee_user_id)
VALUES ('REQ-2026-999', 'Тестовая заявка', 'Проверка ограничения CHECK', 1, 'Done', 1, NULL);