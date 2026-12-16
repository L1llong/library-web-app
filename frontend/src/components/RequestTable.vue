<script setup>
import { computed } from 'vue'
import StatusBadge from './StatusBadge.vue'
import { ROLES } from '../auth.js'
import { STATUS } from '../statuses.js'

const props = defineProps({
  items: { type: Array, required: true },
  userRole: { type: String, default: null },
  currentUserId: { type: Number, default: null },
  // Справочник пользователей [{ id, login, role }] — для подписи исполнителя
  users: { type: Array, default: () => [] }
})

const emit = defineEmits(['assign', 'changeStatus'])

// Manager назначает исполнителя, но только пока заявка в статусе New
const isManager = computed(() => props.userRole === ROLES.MANAGER)

function canAssign() {
  return isManager.value
}

function canAssignNow(item) {
  return item.status === STATUS.NEW
}

// Manager — любые заявки, Librarian — только свои (assigneeUserId === его id)
function canChangeStatus(item) {
  if (props.userRole === ROLES.MANAGER) return true
  if (props.userRole === ROLES.LIBRARIAN) {
    return props.currentUserId !== null && item.assigneeUserId === props.currentUserId
  }
  return false
}

// Есть ли хоть одно действие в строке (чтобы не рисовать пустую ячейку)
function hasActions(item) {
  return canAssign() || canChangeStatus(item)
}

function assigneeLabel(item) {
  if (!item.assigneeUserId) return null
  const user = props.users.find((u) => u.id === item.assigneeUserId)
  return user ? `${user.login} (ID ${user.id})` : `ID ${item.assigneeUserId}`
}
</script>

<template>
  <div class="table-wrap card fade-in">
    <table class="table">
      <thead>
        <tr>
          <th>Номер</th>
          <th>Название книги</th>
          <th>ID книги</th>
          <th>Статус</th>
          <th>Описание</th>
          <th>Исполнитель</th>
          <th>Действия</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="(item, index) in items" :key="item.id" class="row" :style="{ animationDelay: `${index * 40}ms` }">
          <td class="nowrap mono">{{ item.number }}</td>
          <td class="title">{{ item.title }}</td>
          <td>{{ item.bookId }}</td>
          <td><StatusBadge :status="item.status" /></td>
          <td class="desc" :title="item.description">{{ item.description }}</td>
          <td class="nowrap">
            <span v-if="assigneeLabel(item)">{{ assigneeLabel(item) }}</span>
            <span v-else class="muted">не назначен</span>
          </td>
          <td>
            <div v-if="hasActions(item)" class="actions">
              <button v-if="canAssign()" type="button" class="btn btn-secondary btn-sm"
                :disabled="!canAssignNow(item)"
                :title="canAssignNow(item) ? '' : 'Назначать можно только заявки со статусом «Ожидает обработки»'"
                @click="emit('assign', item)">
                Назначить
              </button>
              <button v-if="canChangeStatus(item)" type="button" class="btn btn-primary btn-sm"
                @click="emit('changeStatus', item)">
                Сменить статус
              </button>
            </div>
            <span v-else class="muted">—</span>
          </td>
        </tr>
      </tbody>
    </table>
  </div>
</template>

<style scoped>
.table-wrap {
  overflow-x: auto;
}

.table {
  width: 100%;
  border-collapse: collapse;
  font-size: 0.92rem;
}

th {
  padding: 14px 12px;
  font-size: 0.78rem;
  font-weight: 700;
  text-align: left;
  text-transform: uppercase;
  letter-spacing: 0.04em;
  color: var(--text-muted);
  white-space: nowrap;
  background: var(--surface-alt);
}

td {
  padding: 14px 12px;
  vertical-align: middle;
  border-top: 1px solid var(--border);
}

.row {
  animation: fade-in-up 380ms ease both;
  transition: background var(--transition);
}

.row:hover {
  background: var(--primary-soft);
}

.nowrap {
  white-space: nowrap;
}

.mono {
  font-variant-numeric: tabular-nums;
  font-weight: 600;
}

.title {
  font-weight: 600;
}

/* Длинное описание обрезаем многоточием, полный текст — во всплывающей подсказке */
.desc {
  max-width: 190px;
  overflow: hidden;
  color: var(--text-muted);
  text-overflow: ellipsis;
  white-space: nowrap;
}

.muted {
  color: var(--text-muted);
}

.actions {
  display: flex;
  flex-wrap: wrap;
  gap: 6px;
}
</style>
