<script setup>
import { ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import Spinner from '../components/Spinner.vue'
import { login as loginRequest } from '../api/auth.js'
import { saveSession } from '../auth.js'
import { getErrorMessage, HTTP } from '../errors.js'

const route = useRoute()
const router = useRouter()

// Жёлтый баннер при редиректе с 401
const showAuthNotice = route.query.reason === 'auth'

// Подсказка с учебными учётками — только в режиме разработки (npm run dev)
const isDev = import.meta.env.DEV
const DEMO_PASSWORD = 'Passw0rd!'
const demoAccounts = [
  { login: 'reader', label: 'Читатель' },
  { login: 'librarian', label: 'Библиотекарь' },
  { login: 'manager', label: 'Заведующий' }
]

const loginValue = ref('')
const password = ref('')
const showPassword = ref(false)
const loading = ref(false)
const error = ref('')

function fillDemo(account) {
  loginValue.value = account.login
  password.value = DEMO_PASSWORD
  error.value = ''
}

async function doLogin() {
  if (loading.value) return
  loading.value = true
  error.value = ''

  const result = await loginRequest(loginValue.value.trim(), password.value)
  loading.value = false

  if (!result.ok) {
    // Для входа 401 означает неверную пару логин/пароль, а не «истёк токен»
    error.value =
      result.status === HTTP.UNAUTHORIZED || result.status === HTTP.BAD_REQUEST
        ? 'Неверный логин или пароль'
        : getErrorMessage(result.status, result.data)
    return
  }

  saveSession(result.data)
  router.push('/')
}
</script>

<template>
  <div class="login-page">
    <div class="login-card card fade-in">
      <h1 class="login-title">Вход в систему</h1>
      <p class="login-sub">АИС «БиблиоКонтроль»</p>

      <div v-if="showAuthNotice" class="alert alert-warning">
        Требуется авторизация. Войдите в систему.
      </div>

      <form novalidate @submit.prevent="doLogin">
        <label class="field">
          <span class="field-label">Логин</span>
          <input v-model="loginValue" class="input" name="login" autocomplete="username" autofocus required />
        </label>

        <label class="field">
          <span class="field-label">Пароль</span>
          <span class="password">
            <input v-model="password" class="input" name="password" :type="showPassword ? 'text' : 'password'"
              autocomplete="current-password" required />
            <button type="button" class="password__toggle" :aria-label="showPassword ? 'Скрыть пароль' : 'Показать пароль'"
              @click="showPassword = !showPassword">
              <svg v-if="!showPassword" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor"
                stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
                <path d="M2 12s3.6-7 10-7 10 7 10 7-3.6 7-10 7S2 12 2 12z" />
                <circle cx="12" cy="12" r="3" />
              </svg>
              <svg v-else width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"
                stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
                <path d="M3 3l18 18" />
                <path d="M10.6 5.1A10.4 10.4 0 0 1 12 5c6.4 0 10 7 10 7a17 17 0 0 1-3.2 4.2M6.6 6.6C3.7 8.4 2 12 2 12s3.6 7 10 7c1.7 0 3.2-.4 4.5-1.1" />
                <path d="M9.9 9.9a3 3 0 0 0 4.2 4.2" />
              </svg>
            </button>
          </span>
        </label>

        <button type="submit" class="btn btn-primary btn-block" :disabled="loading">
          <Spinner v-if="loading" :size="16" />
          {{ loading ? 'Входим…' : 'Войти' }}
        </button>

        <p v-if="error" class="field-error login-error" role="alert">{{ error }}</p>
      </form>

      <div v-if="isDev" class="hint">
        <p class="hint__title">Учебные учётки (пароль: {{ DEMO_PASSWORD }})</p>
        <div class="hint__list">
          <button v-for="account in demoAccounts" :key="account.login" type="button" class="hint__item"
            @click="fillDemo(account)">
            <b>{{ account.login }}</b>
            <span>{{ account.label }}</span>
          </button>
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.login-page {
  display: flex;
  align-items: center;
  justify-content: center;
  min-height: calc(100vh - var(--header-h));
  padding: 32px var(--page-gutter);
  background: linear-gradient(135deg, var(--gradient-from), var(--gradient-to));
}

.login-card {
  width: 100%;
  max-width: 420px;
  padding: 36px 32px 28px;
  box-shadow: var(--shadow-lg);
}

.login-title {
  font-size: 1.6rem;
  font-weight: 700;
}

.login-sub {
  margin: 4px 0 24px;
  color: var(--text-muted);
}

.password {
  position: relative;
  display: block;
}

.password .input {
  padding-right: 46px;
}

.password__toggle {
  position: absolute;
  top: 50%;
  right: 6px;
  display: grid;
  place-items: center;
  width: 34px;
  height: 34px;
  color: var(--text-muted);
  cursor: pointer;
  background: none;
  border: none;
  border-radius: var(--radius-sm);
  transform: translateY(-50%);
  transition: color var(--transition), background var(--transition);
}

.password__toggle:hover {
  color: var(--text);
  background: var(--surface-alt);
}

.login-error {
  margin-top: 14px;
  font-size: 0.92rem;
  text-align: center;
}

.hint {
  padding-top: 18px;
  margin-top: 22px;
  border-top: 1px dashed var(--border);
}

.hint__title {
  margin: 0 0 10px;
  font-size: 0.8rem;
  color: var(--text-muted);
}

.hint__list {
  display: grid;
  grid-template-columns: repeat(3, 1fr);
  gap: 8px;
}

.hint__item {
  display: flex;
  flex-direction: column;
  align-items: flex-start;
  gap: 2px;
  padding: 8px 10px;
  font-size: 0.78rem;
  color: var(--text-muted);
  text-align: left;
  cursor: pointer;
  background: var(--surface-alt);
  border: 1px solid transparent;
  border-radius: var(--radius-sm);
  transition: border-color var(--transition), background var(--transition);
}

.hint__item b {
  font-size: 0.85rem;
  color: var(--text);
}

.hint__item:hover {
  background: var(--primary-soft);
  border-color: var(--primary);
}
</style>
