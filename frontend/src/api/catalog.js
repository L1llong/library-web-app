// Справочники книг и пользователей.
//
// ЗАГЛУШКА: GET /api/books и GET /api/users на backend пока не реализованы,
// поэтому данные берутся из статических списков (повторяют db/seed.sql).
//
// ДЛЯ ВКР: когда эндпоинты появятся, достаточно заменить тела getBooks() и getUsers()
// на fetch-запросы (см. закомментированный пример ниже). Интерфейс функций
// (async, массив объектов) менять не нужно — UI останется как есть.

import { ROLES } from '../auth.js'

// Роль, которую можно назначать исполнителем заявки
export const ASSIGNEE_ROLE = ROLES.LIBRARIAN

const BOOKS = [
  { id: 1, title: 'Война и мир', author: 'Л. Н. Толстой' },
  { id: 2, title: 'Преступление и наказание', author: 'Ф. М. Достоевский' },
  { id: 3, title: 'Мастер и Маргарита', author: 'М. А. Булгаков' },
  { id: 4, title: 'Тихий Дон', author: 'М. А. Шолохов' }
]

const USERS = [
  { id: 1, login: 'reader', role: ROLES.READER },
  { id: 2, login: 'librarian', role: ROLES.LIBRARIAN },
  { id: 3, login: 'manager', role: ROLES.MANAGER }
]

// Имитация сетевой задержки, чтобы интерфейс заранее вёл себя как с реальным API
const FAKE_DELAY_MS = 150
const delay = (ms) => new Promise((resolve) => setTimeout(resolve, ms))

/**
 * Список книг: [{ id, title, author }].
 * Будущая реализация:
 *   const response = await fetch(`${import.meta.env.VITE_API_BASE_URL}/api/books`, { headers })
 *   return response.json()
 */
export async function getBooks() {
  await delay(FAKE_DELAY_MS)
  return BOOKS.map((book) => ({ ...book }))
}

/**
 * Список пользователей: [{ id, login, role }].
 * Будущая реализация — GET /api/users.
 */
export async function getUsers() {
  await delay(FAKE_DELAY_MS)
  return USERS.map((user) => ({ ...user }))
}
