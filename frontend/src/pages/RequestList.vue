<script setup>
import { ref, computed, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { getRequests, assignRequest, changeStatus } from '../api/requests.js'
import { getUsers, ASSIGNEE_ROLE } from '../api/catalog.js'
import RequestTable from '../components/RequestTable.vue'
import Modal from '../components/Modal.vue'
import Spinner from '../components/Spinner.vue'
import { getCurrentUser, ROLES } from '../auth.js'
import { getErrorMessage, isAuthError } from '../errors.js'
import { toast } from '../toast.js'
import { STATUS_OPTIONS, FINAL_STATUSES, getStatusLabel } from '../statuses.js'

const router = useRouter()

// Состояние экрана: loading | empty | error | data
const screen = ref('loading')
const items = ref([])
const errorMessage = ref('')
const users = ref([])

// Число строк-заглушек (skeleton) при загрузке
const SKELETON_ROWS = 5

const user = computed(() => getCurrentUser())
const userRole = computed(() => user.value?.role ?? null)
const currentUserId = computed(() => user.value?.id ?? null)

// ---------- Загрузка ----------

function redirectToLogin() {
  router.push({ path: '/login', query: { reason: 'auth' } })
}

async function loadRequests() {
  screen.value = 'loading'
  const result = await getRequests()

  if (!result.ok) {
    if (isAuthError(result.status)) {
      redirectToLogin()
      return
    }
    errorMessage.value = getErrorMessage(result.status, result.data)
    screen.value = 'error'
    return
  }

  items.value = result.data
  screen.value = items.value.length === 0 ? 'empty' : 'data'
}

// Заменяем строку в массиве — таблица обновится без перезагрузки страницы.
// Ответ PATCH может быть неполным (без описания и т.п.), поэтому сливаем со старой строкой.
function replaceItem(updated) {
  const index = items.value.findIndex((i) => i.id === updated.id)
  if (index !== -1) items.value[index] = { ...items.value[index], ...updated }
}

// Общая обработка ошибки действия (назначение / смена статуса): true — ошибка обработана
function handleActionError(result) {
  if (result.ok) return false
  if (isAuthError(result.status)) {
    redirectToLogin()
    return true
  }
  toast.error(getErrorMessage(result.status, result.data))
  return true
}

// ---------- Назначение исполнителя ----------

const assignOpen = ref(false)
const assignTarget = ref(null)
const assigneeId = ref('')
const assignError = ref('')
const assignBusy = ref(false)

function openAssign(item) {
  assignTarget.value = item
  assigneeId.value = ''
  assignError.value = ''
  assignOpen.value = true
}

async function submitAssign() {
  // Исполнителем может быть только библиотекарь (GET /api/users пока нет — берём из catalog.js)
  const candidate = users.value.find((u) => u.id === assigneeId.value)
  if (!candidate) {
    assignError.value = 'Выберите исполнителя.'
    return
  }
  if (candidate.role !== ASSIGNEE_ROLE) {
    assignError.value = 'Исполнителем может быть только библиотекарь.'
    return
  }

  assignBusy.value = true
  const result = await assignRequest(assignTarget.value.id, candidate.id)
  assignBusy.value = false
  assignOpen.value = false

  if (handleActionError(result)) return

  replaceItem(result.data)
  toast.success(`Исполнитель назначен на заявку ${assignTarget.value.number}`)
}

// ---------- Смена статуса ----------

const statusOpen = ref(false)
const confirmOpen = ref(false)
const statusTarget = ref(null)
const newStatus = ref('')
const statusError = ref('')
const statusBusy = ref(false)

function openStatus(item) {
  statusTarget.value = item
  newStatus.value = item.status
  statusError.value = ''
  statusOpen.value = true
}

function submitStatus() {
  if (newStatus.value === statusTarget.value.status) {
    statusError.value = 'Этот статус уже установлен. Выберите другой.'
    return
  }

  // Финальный статус — сначала просим подтверждение
  if (FINAL_STATUSES.includes(newStatus.value)) {
    statusOpen.value = false
    confirmOpen.value = true
    return
  }

  applyStatus()
}

function cancelConfirm() {
  confirmOpen.value = false
  statusOpen.value = true
}

async function applyStatus() {
  statusBusy.value = true
  const result = await changeStatus(statusTarget.value.id, newStatus.value)
  statusBusy.value = false
  statusOpen.value = false
  confirmOpen.value = false

  if (handleActionError(result)) return

  replaceItem(result.data)
  toast.success(
    `Статус заявки ${statusTarget.value.number}: «${getStatusLabel(newStatus.value)}»`
  )
}

onMounted(async () => {
  loadRequests()
  users.value = await getUsers()
})
</script>

<template>
  <div class="container">
    <div class="page-head">
      <h1 class="page-title">Список заявок на выдачу книг</h1>
      <div class="head-right">
        <span v-if="screen === 'data' || screen === 'empty'" class="chip">Всего заявок: {{ items.length }}</span>
        <button type="button" class="btn btn-secondary btn-sm" :disabled="screen === 'loading'"
          @click="loadRequests">
          Обновить
        </button>
      </div>
    </div>

    <!-- Загрузка: скелетон -->
    <div v-if="screen === 'loading'" class="card skeleton" aria-busy="true">
      <div class="skeleton__label">
        <Spinner :size="18" /> Загружаем заявки…
      </div>
      <div v-for="n in SKELETON_ROWS" :key="n" class="skeleton__row" />
    </div>

    <!-- Пусто -->
    <div v-else-if="screen === 'empty'" class="card state fade-in">
      <div class="state__icon" aria-hidden="true">📭</div>
      <h2 class="state__title">Заявок пока нет</h2>
      <p class="state__text">Как только появится первая заявка на выдачу книги, она отобразится здесь.</p>
      <router-link v-if="userRole !== ROLES.MANAGER" to="/new" class="btn btn-primary">Создать заявку</router-link>
    </div>

    <!-- Ошибка -->
    <div v-else-if="screen === 'error'" class="card state fade-in" role="alert">
      <div class="state__icon" aria-hidden="true">⚠️</div>
      <h2 class="state__title">Не удалось загрузить заявки</h2>
      <p class="state__text">{{ errorMessage }}</p>
      <button type="button" class="btn btn-primary" @click="loadRequests">Повторить</button>
    </div>

    <!-- Данные -->
    <RequestTable v-else :items="items" :user-role="userRole" :current-user-id="currentUserId" :users="users"
      @assign="openAssign" @change-status="openStatus" />

    <!-- Модалка: назначение исполнителя -->
    <Modal v-model="assignOpen" title="Назначение исполнителя">
      <p class="modal-text">
        Заявка <b>{{ assignTarget?.number }}</b> · {{ assignTarget?.title }}
      </p>
      <label class="field">
        <span class="field-label">Исполнитель</span>
        <select v-model="assigneeId" class="input" :class="{ 'is-invalid': assignError }" @change="assignError = ''">
          <option value="" disabled>— выберите пользователя —</option>
          <option v-for="u in users" :key="u.id" :value="u.id">{{ u.login }} (ID {{ u.id }})</option>
        </select>
        <p v-if="assignError" class="field-error" role="alert">{{ assignError }}</p>
        <p v-else class="field-hint">Исполнителем может быть только библиотекарь.</p>
      </label>
      <template #footer>
        <button type="button" class="btn btn-ghost" @click="assignOpen = false">Отмена</button>
        <button type="button" class="btn btn-primary" :disabled="assignBusy" @click="submitAssign">
          <Spinner v-if="assignBusy" :size="16" />
          Назначить
        </button>
      </template>
    </Modal>

    <!-- Модалка: смена статуса -->
    <Modal v-model="statusOpen" title="Смена статуса">
      <p class="modal-text">
        Заявка <b>{{ statusTarget?.number }}</b> · {{ statusTarget?.title }}
      </p>
      <label class="field">
        <span class="field-label">Новый статус</span>
        <select v-model="newStatus" class="input" :class="{ 'is-invalid': statusError }" @change="statusError = ''">
          <option v-for="s in STATUS_OPTIONS" :key="s" :value="s">{{ getStatusLabel(s) }}</option>
        </select>
        <p v-if="statusError" class="field-error" role="alert">{{ statusError }}</p>
      </label>
      <template #footer>
        <button type="button" class="btn btn-ghost" @click="statusOpen = false">Отмена</button>
        <button type="button" class="btn btn-primary" :disabled="statusBusy" @click="submitStatus">
          <Spinner v-if="statusBusy" :size="16" />
          Сохранить
        </button>
      </template>
    </Modal>

    <!-- Модалка: подтверждение финального статуса -->
    <Modal v-model="confirmOpen" title="Подтвердите действие" :close-on-overlay="false" @close="cancelConfirm">
      <p class="modal-text">
        Статус «{{ getStatusLabel(newStatus) }}» — финальный для заявки <b>{{ statusTarget?.number }}</b>.
        Продолжить?
      </p>
      <template #footer>
        <button type="button" class="btn btn-ghost" @click="cancelConfirm">Назад</button>
        <button type="button" class="btn btn-primary" :disabled="statusBusy" @click="applyStatus">
          <Spinner v-if="statusBusy" :size="16" />
          Да, продолжить
        </button>
      </template>
    </Modal>
  </div>
</template>

<style scoped>
.head-right {
  display: flex;
  align-items: center;
  gap: 12px;
}

.modal-text {
  margin: 0 0 16px;
  color: var(--text-muted);
}

.modal-text b {
  color: var(--text);
}

/* Скелетон загрузки */
.skeleton {
  padding: 20px 24px 24px;
}

.skeleton__label {
  display: flex;
  align-items: center;
  gap: 10px;
  margin-bottom: 16px;
  font-weight: 600;
  color: var(--primary);
}

.skeleton__row {
  height: 44px;
  margin-bottom: 10px;
  background: linear-gradient(90deg, var(--surface-alt) 25%, var(--border) 37%, var(--surface-alt) 63%);
  background-size: 800px 100%;
  border-radius: var(--radius-sm);
  animation: shimmer 1.4s linear infinite;
}

/* Пустое состояние и ошибка */
.state {
  display: flex;
  flex-direction: column;
  align-items: center;
  padding: 56px 24px;
  text-align: center;
}

.state__icon {
  font-size: 2.8rem;
}

.state__title {
  margin: 12px 0 6px;
  font-size: 1.2rem;
}

.state__text {
  max-width: 420px;
  margin: 0 0 22px;
  color: var(--text-muted);
}
</style>
