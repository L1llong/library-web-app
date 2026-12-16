// Единая обработка ошибок API.
// Сервер возвращает RFC 7807 ProblemDetails: { type, title, status, detail, instance, traceId }.
// Мок и старые эндпоинты могут вернуть { error: '...' } или { title: '...' } — это тоже учтено.

export const HTTP = {
  NETWORK: 0, // fetch не дошёл до сервера
  BAD_REQUEST: 400,
  UNAUTHORIZED: 401,
  FORBIDDEN: 403,
  NOT_FOUND: 404,
  CONFLICT: 409,
  SERVER_ERROR: 500
}

// Запасные тексты, если сервер не прислал detail
const FALLBACK_MESSAGES = {
  [HTTP.NETWORK]: 'Нет связи с сервером. Проверьте, что backend запущен.',
  [HTTP.BAD_REQUEST]: 'Некорректный запрос. Проверьте введённые данные.',
  [HTTP.UNAUTHORIZED]: 'Требуется авторизация. Войдите в систему.',
  [HTTP.FORBIDDEN]: 'Нет прав для выполнения этого действия.',
  [HTTP.NOT_FOUND]: 'Заявка не найдена.',
  [HTTP.CONFLICT]: 'Действие невозможно в текущем состоянии заявки.',
  [HTTP.SERVER_ERROR]: 'Сервер не смог обработать запрос. Попробуйте позже.'
}

// Текст ошибки, который прислал сервер (приоритет: detail -> title -> error)
function serverText(data) {
  if (!data || typeof data !== 'object') return ''
  return data.detail || data.title || data.error || ''
}

export function isAuthError(status) {
  return status === HTTP.UNAUTHORIZED
}

/**
 * Человекочитаемое сообщение по коду ответа.
 * 401/403/500/0 — фиксированные тексты; 400/404/409 — detail с сервера.
 */
export function getErrorMessage(status, data) {
  if (
    status === HTTP.NETWORK ||
    status === HTTP.UNAUTHORIZED ||
    status === HTTP.FORBIDDEN ||
    status === HTTP.SERVER_ERROR
  ) {
    return FALLBACK_MESSAGES[status]
  }

  const text = serverText(data)
  if (text) return text

  return FALLBACK_MESSAGES[status] || `Ошибка ${status}. Повторите попытку позже.`
}

// Ключи полей формы создания заявки
const FORM_FIELDS = ['title', 'bookId', 'description']

/**
 * Ошибки валидации по полям из ответа 400.
 * Понимает ProblemDetails { errors: { Title: ['...'] } } и плоский вид { title: '...' }.
 * Возвращает объект вида { title?: string, bookId?: string, description?: string }.
 */
export function extractFieldErrors(data) {
  const result = {}
  if (!data || typeof data !== 'object') return result

  const source = data.errors && typeof data.errors === 'object' ? data.errors : data

  for (const [key, value] of Object.entries(source)) {
    const field = FORM_FIELDS.find((name) => name.toLowerCase() === key.toLowerCase())
    if (!field) continue

    const message = Array.isArray(value) ? value[0] : value
    if (typeof message === 'string' && message) result[field] = message
  }

  return result
}
