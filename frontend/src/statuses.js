// Статусы заявок и их русские подписи (единый источник для таблицы, бейджей и модалок).

export const STATUS = {
  NEW: 'New',
  IN_PROGRESS: 'InProgress',
  CLOSED: 'Closed',
  CANCELLED: 'Cancelled'
}

export const STATUS_LABELS = {
  [STATUS.NEW]: 'Ожидает обработки',
  [STATUS.IN_PROGRESS]: 'Готовится к выдаче',
  [STATUS.CLOSED]: 'Выдана',
  [STATUS.CANCELLED]: 'Отменена'
}

// Порядок для select в модалке смены статуса
export const STATUS_OPTIONS = [
  STATUS.NEW,
  STATUS.IN_PROGRESS,
  STATUS.CLOSED,
  STATUS.CANCELLED
]

// Финальные статусы: при переходе в них запрашиваем подтверждение
export const FINAL_STATUSES = [STATUS.CLOSED, STATUS.CANCELLED]

export function getStatusLabel(status) {
  return STATUS_LABELS[status] || status
}
