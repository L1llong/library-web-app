// Система уведомлений без Pinia: общий реактивный массив, который показывает Toast.vue.
import { reactive } from 'vue'

// Время жизни уведомления до автоскрытия, мс
export const TOAST_DURATION_MS = 3000

export const TOAST_TYPES = {
  SUCCESS: 'success',
  ERROR: 'error',
  INFO: 'info'
}

export const toasts = reactive([])

let nextId = 1

export function removeToast(id) {
  const index = toasts.findIndex((t) => t.id === id)
  if (index !== -1) toasts.splice(index, 1)
}

export function showToast(message, type = TOAST_TYPES.INFO, duration = TOAST_DURATION_MS) {
  const id = nextId++
  toasts.push({ id, message, type })
  setTimeout(() => removeToast(id), duration)
  return id
}

// Короткие обёртки: toast.success('Готово')
export const toast = {
  success: (message) => showToast(message, TOAST_TYPES.SUCCESS),
  error: (message) => showToast(message, TOAST_TYPES.ERROR),
  info: (message) => showToast(message, TOAST_TYPES.INFO)
}
