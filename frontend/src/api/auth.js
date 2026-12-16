// POST /api/auth/login. Вход всегда идёт через реальный API (мок касается только заявок).

const baseUrl = import.meta.env.VITE_API_BASE_URL

// Возвращает { ok, status, data } — тот же формат, что и в requests.js
export async function login(loginValue, password) {
  try {
    const response = await fetch(`${baseUrl}/api/auth/login`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ login: loginValue, password })
    })

    let data = null
    try {
      data = await response.json()
    } catch {
      data = null
    }

    return { ok: response.ok, status: response.status, data: data || {} }
  } catch {
    return { ok: false, status: 0, data: { error: 'Нет связи с сервером' } }
  }
}
