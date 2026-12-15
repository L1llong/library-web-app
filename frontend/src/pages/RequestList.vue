<script setup>
import { ref, onMounted, computed } from 'vue'
import { useRouter } from 'vue-router'
import { getRequests, assignRequest, changeStatus } from '../api/requests.js'
import RequestTable from '../components/RequestTable.vue'

const router = useRouter()

const screen = ref('loading')
const items = ref([])
const errorMessage = ref('')

const userRole = computed(() => {
  const token = localStorage.getItem('token')
  if (!token) return null
  try {
    const payload = JSON.parse(atob(token.split('.')[1]))
    return payload.role || payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role']
  } catch {
    return null
  }
})

const currentUserId = computed(() => {
  const token = localStorage.getItem('token')
  if (!token) return null
  try {
    const payload = JSON.parse(atob(token.split('.')[1]))
    const id = payload.nameid || payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier']
    return id ? parseInt(id) : null
  } catch {
    return null
  }
})

async function loadRequests() {
  screen.value = 'loading'
  const result = await getRequests()

  if (!result.ok) {
    if (result.status === 401) {
      router.push({ path: '/login', query: { reason: 'auth' } })
      return
    }
    if (result.status === 403) {
      screen.value = 'error'
      errorMessage.value = 'Нет прав для просмотра заявок.'
      return
    }
    screen.value = 'error'
    if (result.status === 0) {
      errorMessage.value = 'Нет связи с сервером. Проверьте, что приложение запущено.'
    } else if (result.status === 500) {
      errorMessage.value = 'Сервер не смог обработать запрос.'
    } else {
      errorMessage.value = `Ошибка ${result.status}: ${result.data?.error || 'Неизвестная ошибка'}`
    }
    return
  }

  if (result.data.length === 0) {
    screen.value = 'empty'
  } else {
    items.value = result.data
    screen.value = 'data'
  }
}

async function handleAssign(item) {
  // Показываем список пользователей для выбора
  const userList = `Доступные пользователи:\n1 - reader (Читатель)\n2 - librarian (Библиотекарь)\n3 - manager (Заведующий)\n\nИсполнителем может быть только библиотекарь.`

  const assigneeUserId = prompt(
    `Назначить исполнителя на заявку ${item.number}.\n\n${userList}\n\nВведите ID исполнителя:`
  )
  if (!assigneeUserId) return

  const userId = parseInt(assigneeUserId)
  if (isNaN(userId) || userId <= 0) {
    alert('Некорректный ID исполнителя')
    return
  }

  // Валидация: исполнитель должен быть Librarian (id=2)
  // В реальном приложении здесь был бы запрос к GET /api/users
  // Для MVP проверяем по ID из seed.sql
  if (userId !== 2) {
    alert('Исполнителем может быть только библиотекарь (ID=2). Выбран неправильный пользователь.')
    return
  }

  const result = await assignRequest(item.id, userId)

  if (!result.ok) {
    if (result.status === 403) {
      alert('Нет прав для назначения исполнителя')
    } else if (result.status === 404) {
      alert('Заявка не найдена')
    } else if (result.status === 0) {
      alert('Нет связи с сервером')
    } else {
      alert(`Ошибка ${result.status}: ${result.data?.detail || result.data?.title || 'Неизвестная ошибка'}`)
    }
    return
  }

  // Обновляем строку в списке без F5
  const index = items.value.findIndex(i => i.id === item.id)
  if (index !== -1) {
    items.value[index] = result.data
  }

  alert(`Исполнитель успешно назначен на заявку ${item.number}`)
}

async function handleChangeStatus(item) {
  const statusLabels = {
    'New': 'Ожидает обработки',
    'InProgress': 'Готовится к выдаче',
    'Closed': 'Выдана',
    'Cancelled': 'Отменена'
  }

  const currentLabel = statusLabels[item.status] || item.status

  const newStatus = prompt(
    `Сменить статус заявки ${item.number}.\n\nТекущий статус: ${item.status} (${currentLabel})\n\nДоступные статусы:\n- New (Ожидает обработки)\n- InProgress (Готовится к выдаче)\n- Closed (Выдана)\n- Cancelled (Отменена)\n\nВведите новый статус (можно вернуть из финального, если ошиблись):`
  )
  if (!newStatus) return

  const validStatuses = ['New', 'InProgress', 'Closed', 'Cancelled']
  if (!validStatuses.includes(newStatus)) {
    alert(`Недопустимый статус. Доступные: ${validStatuses.map(s => `${s} (${statusLabels[s]})`).join(', ')}`)
    return
  }

  if (newStatus === item.status) {
    alert(`Статус уже "${currentLabel}". Изменение не требуется.`)
    return
  }

  // Предупреждение при переходе в финальный статус
  if ((newStatus === 'Closed' || newStatus === 'Cancelled') &&
    (item.status !== 'Closed' && item.status !== 'Cancelled')) {
    const confirm = window.confirm(
      `Внимание: "${statusLabels[newStatus]}" - финальный статус.\nЗаявку можно будет вернуть в работу, но это зарезервируйте в истории.\n\nПродолжить?`
    )
    if (!confirm) return
  }

  const result = await changeStatus(item.id, newStatus)

  if (!result.ok) {
    if (result.status === 403) {
      alert('Нет прав для смены статуса этой заявки')
    } else if (result.status === 404) {
      alert('Заявка не найдена')
    } else if (result.status === 409) {
      alert(`Конфликт: ${result.data?.detail || 'Недопустимый переход статуса'}`)
    } else if (result.status === 0) {
      alert('Нет связи с сервером')
    } else {
      alert(`Ошибка ${result.status}: ${result.data?.detail || result.data?.title || 'Неизвестная ошибка'}`)
    }
    return
  }

  const index = items.value.findIndex(i => i.id === item.id)
  if (index !== -1) {
    items.value[index] = result.data
  }

  alert(`Статус заявки ${item.number} изменён на "${statusLabels[newStatus] || newStatus}"`)
}

onMounted(loadRequests)
</script>

<template>
  <main>
    <h2>Список заявок на выдачу книг</h2>

    <p v-if="screen === 'loading'">
      Загрузка...
    </p>

    <p v-else-if="screen === 'empty'">
      Записей пока нет
    </p>

    <p v-else-if="screen === 'error'" class="error">
      {{ errorMessage }}
    </p>

    <RequestTable v-else-if="screen === 'data'" :items="items" :user-role="userRole" :current-user-id="currentUserId"
      @assign="handleAssign" @change-status="handleChangeStatus" />
  </main>
</template>

<style scoped>
.error {
  color: #c0392b;
  font-weight: bold;
}
</style>