import {
    mockGetRequests,
    mockCreateRequest
} from './mockRequests.js'

// Переключатель: true = используем mock, false = настоящий fetch к API
const USE_MOCK = false

const baseUrl = import.meta.env.VITE_API_BASE_URL

// GET /api/requests
export async function getRequests() {
    if (USE_MOCK) {
        return mockGetRequests()
    }

    try {
        const token = localStorage.getItem('token')
        const response = await fetch(`${baseUrl}/api/requests`, {
            headers: {
                'Authorization': `Bearer ${token}`
            }
        })
        if (!response.ok) {
            throw new Error(`HTTP ${response.status}`)
        }
        const data = await response.json()
        return { ok: true, status: response.status, data }
    } catch (error) {
        return { ok: false, status: 0, data: { error: 'Нет связи с сервером' } }
    }
}

// POST /api/requests
export async function createRequest(body) {
    if (USE_MOCK) {
        return mockCreateRequest(body)
    }

    try {
        const token = localStorage.getItem('token')
        const response = await fetch(`${baseUrl}/api/requests`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'Authorization': `Bearer ${token}`
            },
            body: JSON.stringify(body)
        })

        const data = await response.json()

        if (!response.ok) {
            return { ok: false, status: response.status, data }
        }

        return { ok: true, status: response.status, data }
    } catch (error) {
        return { ok: false, status: 0, data: { error: 'Нет связи с сервером' } }
    }
}