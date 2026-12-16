// Работа с сессией и JWT. Единственное место, где разбирается токен.
import { reactive } from 'vue'

// Ключи localStorage
export const STORAGE_KEYS = {
  TOKEN: 'token',
  ROLE: 'userRole',
  USER_ID: 'userId'
}

// Роли системы (совпадают с backend)
export const ROLES = {
  READER: 'Reader',
  LIBRARIAN: 'Librarian',
  MANAGER: 'Manager'
}

// Русские подписи ролей
export const ROLE_LABELS = {
  [ROLES.READER]: 'Читатель',
  [ROLES.LIBRARIAN]: 'Библиотекарь',
  [ROLES.MANAGER]: 'Заведующий'
}

// Имена claim'ов в payload (ASP.NET Core выдаёт и короткие, и полные URI)
const CLAIM_ROLE = 'http://schemas.microsoft.com/ws/2008/06/identity/claims/role'
const CLAIM_USER_ID = 'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier'
const CLAIM_LOGIN = 'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name'

function readStorage(key) {
  try {
    return localStorage.getItem(key)
  } catch {
    return null
  }
}

// Реактивное состояние: шапка и страницы обновляются сразу после входа/выхода
const state = reactive({ token: readStorage(STORAGE_KEYS.TOKEN) })

// Разбор payload JWT (base64url -> JSON, с поддержкой кириллицы). null при ошибке.
export function parseJwt(token) {
  if (!token) return null
  try {
    const base64 = token.split('.')[1].replace(/-/g, '+').replace(/_/g, '/')
    const binary = atob(base64)
    const bytes = Uint8Array.from(binary, (ch) => ch.charCodeAt(0))
    return JSON.parse(new TextDecoder().decode(bytes))
  } catch {
    return null
  }
}

// Роль в токене может прийти строкой или массивом
function pickRole(payload) {
  const raw = payload.role ?? payload[CLAIM_ROLE]
  return Array.isArray(raw) ? raw[0] : raw || null
}

/**
 * Текущий пользователь из токена: { id, login, role } или null.
 * Читает реактивное состояние, поэтому безопасно вызывать внутри computed.
 */
export function getCurrentUser() {
  const payload = parseJwt(state.token)
  if (!payload) return null

  const rawId = payload.nameid ?? payload[CLAIM_USER_ID]
  const id = Number.parseInt(rawId, 10)

  return {
    id: Number.isNaN(id) ? null : id,
    login: payload.name ?? payload[CLAIM_LOGIN] ?? '',
    role: pickRole(payload)
  }
}

export function isAuthenticated() {
  return !!state.token
}

// Сохранить результат POST /api/auth/login: { id, login, role, token }
export function saveSession({ token, role, id }) {
  localStorage.setItem(STORAGE_KEYS.TOKEN, token)
  localStorage.setItem(STORAGE_KEYS.ROLE, role)
  localStorage.setItem(STORAGE_KEYS.USER_ID, String(id))
  state.token = token
}

// Выход: удалить token, userRole, userId
export function clearSession() {
  localStorage.removeItem(STORAGE_KEYS.TOKEN)
  localStorage.removeItem(STORAGE_KEYS.ROLE)
  localStorage.removeItem(STORAGE_KEYS.USER_ID)
  state.token = null
}
