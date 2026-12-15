import {
    mockGetRequests,
    mockCreateRequest
} from './mockRequests.js'

const USE_MOCK = import.meta.env.VITE_USE_MOCK !== 'false'

const baseUrl = import.meta.env.VITE_API_BASE_URL

async function readBody(response) {
    try {
        return await response.json()
    } catch {
        return null
    }
}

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

        const data = await readBody(response)

        if (!response.ok) {
            return { ok: false, status: response.status, data: data || {} }
        }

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

        const data = await readBody(response)

        if (!response.ok) {
            return { ok: false, status: response.status, data: data || {} }
        }

        return { ok: true, status: response.status, data }
    } catch (error) {
        return { ok: false, status: 0, data: { error: 'Нет связи с сервером' } }
    }
}

// PATCH /api/requests/{id}/assignee
export async function assignRequest(id, assigneeUserId) {
    try {
        const token = localStorage.getItem('token')
        const response = await fetch(`${baseUrl}/api/requests/${id}/assignee`, {
            method: 'PATCH',
            headers: {
                'Content-Type': 'application/json',
                'Authorization': `Bearer ${token}`
            },
            body: JSON.stringify({ assigneeUserId })
        })

        const data = await readBody(response)

        if (!response.ok) {
            return { ok: false, status: response.status, data: data || {} }
        }

        return { ok: true, status: response.status, data }
    } catch (error) {
        return { ok: false, status: 0, data: { error: 'Нет связи с сервером' } }
    }
}

// PATCH /api/requests/{id}/status
export async function changeStatus(id, status) {
    try {
        const token = localStorage.getItem('token')
        const response = await fetch(`${baseUrl}/api/requests/${id}/status`, {
            method: 'PATCH',
            headers: {
                'Content-Type': 'application/json',
                'Authorization': `Bearer ${token}`
            },
            body: JSON.stringify({ status })
        })

        const data = await readBody(response)

        if (!response.ok) {
            return { ok: false, status: response.status, data: data || {} }
        }

        return { ok: true, status: response.status, data }
    } catch (error) {
        return { ok: false, status: 0, data: { error: 'Нет связи с сервером' } }
    }
}