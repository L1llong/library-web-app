# Матрица ролей и доступа

## Учебные учётки

| Логин       | Роль (в БД) | Описание                                                                | Пароль (учебный) |
| :---------- | :---------- | :---------------------------------------------------------------------- | :--------------- |
| `reader`    | Reader      | Читатель: создаёт заявки на книги                                       | `Passw0rd!`      |
| `librarian` | Librarian   | Библиотекарь-исполнитель: меняет статус только своих назначенных заявок | `Passw0rd!`      |
| `manager`   | Manager     | Заведующий филиалом: назначает исполнителей, может менять любые статусы | `Passw0rd!`      |

> **Важно:** Пароли в PostgreSQL хранятся как хеш (ASP.NET Identity `PasswordHasher`). В коде и Git открытый текст пароля отсутствует.

## Матрица «Роль × Действие»

| Действие / Endpoint                                                    | Reader (`reader`)     | Librarian (`librarian`)                        | Manager (`manager`)   | Гость (без токена)       |
| :--------------------------------------------------------------------- | :-------------------- | :--------------------------------------------- | :-------------------- | :----------------------- |
| `POST /api/requests` <br> *(Создать заявку)*                           | Да → `201 Created`    | Да → `201 Created`                             | Нет → `403 Forbidden` | Нет → `401 Unauthorized` |
| `PATCH /api/requests/{id}/assignee` <br> *(Назначить исполнителя)*     | Нет → `403 Forbidden` | Нет → `403 Forbidden`                          | Да → `200 OK`         | Нет → `401 Unauthorized` |
| `PATCH /api/requests/{id}/status` <br> *(Сменить статус СВОЕЙ заявки)* | Нет → `403 Forbidden` | Да, если `assigneeUserId == userId` → `200 OK` | Да → `200 OK`         | Нет → `401 Unauthorized` |
| `PATCH /api/requests/{id}/status` <br> *(Сменить статус ЧУЖОЙ заявки)* | Нет → `403 Forbidden` | Нет → `403 Forbidden`                          | Да → `200 OK`         | Нет → `401 Unauthorized` |
| `GET /api/requests` <br> *(Получить список)*                           | Да → `200 OK`         | Да → `200 OK`                                  | Да → `200 OK`         | Нет → `401 Unauthorized` |

## Сценарий по ТЗ

1. **Reader** создаёт заявку → статус `New`
2. **Manager** назначает **Librarian** исполнителем → `assigneeUserId = id библиотекаря`
3. **Librarian** меняет статус на `InProgress` → `Closed` или `Cancelled`

## Доказательства безопасности

| Проверка                             | Ожидаемый результат                             | Где демонстрировать     |
| :----------------------------------- | :---------------------------------------------- | :---------------------- |
| Запрос без токена                    | `401 Unauthorized`                              | Postman / Network tab   |
| Manager создаёт заявку               | `403 Forbidden`                                 | Postman                 |
| Reader назначает исполнителя         | `403 Forbidden`                                 | Postman                 |
| Librarian назначает исполнителя      | `403 Forbidden`                                 | Postman                 |
| Librarian меняет статус чужой заявки | `403 Forbidden`                                 | Postman                 |
| Librarian меняет статус своей заявки | `200 OK`                                        | Postman                 |
| Manager меняет статус любой заявки   | `200 OK`                                        | Postman                 |
| XSS-атака в описании                 | Текст `<script>...` виден, `alert` не всплывает | Vue UI (список заявок)  |
| Хранение пароля в БД                 | Длинная строка хеша, не `Passw0rd!`             | pgAdmin / psql `SELECT` |

## Способ аутентификации

- **Тип:** JWT (JSON Web Token).
- **Передача:** Заголовок `Authorization: Bearer <token>`.
- **Хранение секрета:** User Secrets (`dotnet user-secrets`), не в `appsettings.json` и не в Git.
- **CSRF:** Не настраивался, так как токен передаётся в заголовке, а не в cookie.