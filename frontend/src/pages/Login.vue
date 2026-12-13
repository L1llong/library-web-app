<script setup>
import { ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'

const route = useRoute()

const notice = ref('')
if (route.query.reason === 'auth') {
  notice.value = 'Требуется авторизация. Войдите в систему, чтобы создать заявку.'
}

const router = useRouter()

const login = ref('')
const password = ref('')
const loading = ref(false)
const error = ref('')

const doLogin = async () => {
  loading.value = true
  error.value = ''

  try {
    const response = await fetch('http://localhost:5000/api/auth/login', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({
        login: login.value,
        password: password.value
      })
    })

    if (!response.ok) {
      throw new Error('Неверный логин или пароль')
    }

    const data = await response.json()

    // Сохраняем токен и данные пользователя
    localStorage.setItem('token', data.token)
    localStorage.setItem('userRole', data.role)
    localStorage.setItem('userId', data.id.toString())

    // Переход на главную страницу
    router.push('/')
  } catch (e) {
    error.value = e.message
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <main>
    <h2>Вход в систему</h2>
    <p v-if="notice" class="notice">{{ notice }}</p>
    <form @submit.prevent="doLogin">
      <label for="login">
        Логин
        <input id="login" v-model="login" name="login" autofocus required />
      </label>

      <label for="password">
        Пароль
        <input id="password" v-model="password" name="password" type="password" required />
      </label>

      <button type="submit" :disabled="loading">
        {{ loading ? 'Вход...' : 'Войти' }}
      </button>

      <p v-if="error" class="error">{{ error }}</p>
    </form>
  </main>
</template>

<style scoped>
main {
  max-width: 400px;
  margin: 100px auto;
  padding: 2rem;
  border: 1px solid #ddd;
  border-radius: 8px;
}

label {
  display: block;
  margin-bottom: 1rem;
}

input {
  display: block;
  width: 100%;
  margin-top: 0.5rem;
  padding: 0.5rem;
  box-sizing: border-box;
}

button {
  width: 100%;
  padding: 0.75rem;
  background: #007bff;
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  font-size: 1rem;
}

button:disabled {
  background: #ccc;
  cursor: not-allowed;
}

.error {
  color: red;
  margin-top: 1rem;
}

.notice {
  background: #fff3cd;
  color: #856404;
  border: 1px solid #ffeeba;
  padding: 8px 12px;
  border-radius: 4px;
  margin-bottom: 12px;
  font-size: 14px;
}
</style>