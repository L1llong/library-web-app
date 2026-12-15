<script setup>
import { ref, watch } from 'vue'
import { useRoute } from 'vue-router'

const route = useRoute()

const isLoggedIn = ref(!!localStorage.getItem('token'))

// Пересчитываем при смене маршрута (после login/logout)
watch(() => route.path, () => {
  isLoggedIn.value = !!localStorage.getItem('token')
})

function logout() {
  localStorage.removeItem('token')
  localStorage.removeItem('userRole')
  localStorage.removeItem('userId')
  // Полная перезагрузка SPA - надёжнее, чем router.push
  window.location.href = '/login'
}
</script>

<template>
  <header>
    <nav>
      <router-link to="/">
        Список заявок
      </router-link>
      <router-link to="/new">
        Создать заявку
      </router-link>
      <router-link v-if="!isLoggedIn" to="/login">
        Вход
      </router-link>
      <a v-else href="#" @click.prevent="logout">
        Выйти
      </a>
    </nav>
  </header>
</template>

<style scoped>
header {
  background: #f0f0f0;
  padding: 10px;
  margin-bottom: 20px;
}

nav {
  display: flex;
  gap: 15px;
}

a {
  text-decoration: none;
  color: #333;
  font-weight: bold;
}

a.router-link-active {
  color: #007bff;
  text-decoration: underline;
}
</style>