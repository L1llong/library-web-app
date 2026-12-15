<script setup>
import { computed } from 'vue'

const props = defineProps({
  items: {
    type: Array,
    required: true
  },
  userRole: {
    type: String,
    default: null
  },
  currentUserId: {
    type: Number,
    default: null
  }
})

const emit = defineEmits(['assign', 'changeStatus'])

function canAssign(item) {
  return props.userRole === 'Manager'
}

function canChangeStatus(item) {
  if (props.userRole === 'Manager') return true
  if (props.userRole === 'Librarian' && item.assigneeUserId === props.currentUserId) return true
  return false
}

function getStatusLabel(status) {
  const labels = {
    'New': 'Ожидает обработки',
    'InProgress': 'Готовится к выдаче',
    'Closed': 'Выдана',
    'Cancelled': 'Отменена'
  }
  return labels[status] || status
}
</script>

<template>
  <table>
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
      <tr v-for="item in items" :key="item.id">
        <td>{{ item.number }}</td>
        <td>{{ item.title }}</td>
        <td>{{ item.bookId }}</td>
        <td>{{ getStatusLabel(item.status) }}</td>
        <td>{{ item.description }}</td>
        <td>{{ item.assigneeUserId ? `ID ${item.assigneeUserId}` : '-' }}</td>
        <td>
          <button v-if="canAssign(item)" @click="emit('assign', item)" :disabled="item.status !== 'New'">
            Назначить
          </button>
          <button v-if="canChangeStatus(item)" @click="emit('changeStatus', item)">
            Сменить статус
          </button>
        </td>
      </tr>
    </tbody>
  </table>
</template>

<style scoped>
table {
  width: 100%;
  border-collapse: collapse;
  margin-top: 10px;
}

th,
td {
  border: 1px solid #ddd;
  padding: 8px;
  text-align: left;
}

th {
  background: #f5f5f5;
}

button {
  margin-right: 5px;
  padding: 4px 8px;
  cursor: pointer;
}

button:disabled {
  opacity: 0.5;
  cursor: not-allowed;
}
</style>