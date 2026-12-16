<script setup>
import { computed } from 'vue'
import { useRouter } from 'vue-router'
import { getCurrentUser, isAuthenticated, clearSession, ROLES, ROLE_LABELS } from '../auth.js'
import { THEMES, currentTheme, setTheme } from '../theme.js'

const router = useRouter()

const user = computed(() => getCurrentUser())
const loggedIn = computed(() => isAuthenticated())

// Manager по ТЗ заявки не создаёт — ссылку скрываем
const canCreate = computed(() => user.value?.role !== ROLES.MANAGER)

const roleLabel = computed(() => ROLE_LABELS[user.value?.role] || user.value?.role || '')

function logout() {
  clearSession()
  router.push('/login')
}
</script>

<template>
  <header class="header">
    <div class="header__inner">
      <router-link to="/" class="brand">
        <span class="brand__logo" aria-hidden="true">
          <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"
            stroke-linecap="round" stroke-linejoin="round">
            <path d="M4 5.5A2.5 2.5 0 0 1 6.5 3H20v15H6.5A2.5 2.5 0 0 0 4 20.5v-15z" />
            <path d="M4 20.5A2.5 2.5 0 0 0 6.5 23H20v-5" />
          </svg>
        </span>
        <span class="brand__name">АИС БиблиоКонтроль</span>
      </router-link>

      <nav class="nav">
        <router-link to="/" class="nav__link">Список заявок</router-link>
        <router-link v-if="canCreate" to="/new" class="nav__link">Создать заявку</router-link>
      </nav>

      <div class="header__right">
        <div class="themes" role="group" aria-label="Цветовая палитра">
          <button v-for="theme in THEMES" :key="theme.id" type="button" class="theme-dot"
            :class="{ 'theme-dot--active': currentTheme === theme.id }" :style="{ background: theme.color }"
            :title="theme.label" :aria-label="`Палитра «${theme.label}»`" :aria-pressed="currentTheme === theme.id"
            @click="setTheme(theme.id)" />
        </div>

        <template v-if="loggedIn">
          <div class="user">
            <span class="user__name">{{ user?.login || 'Пользователь' }}</span>
            <span v-if="roleLabel" class="chip user__role">{{ roleLabel }}</span>
          </div>
          <button type="button" class="btn btn-secondary btn-sm" @click="logout">Выйти</button>
        </template>
        <router-link v-else to="/login" class="btn btn-primary btn-sm">Вход</router-link>
      </div>
    </div>
  </header>
</template>

<style scoped>
.header {
  position: fixed;
  top: 0;
  right: 0;
  left: 0;
  z-index: var(--z-header);
  height: var(--header-h);
  background: color-mix(in srgb, var(--surface) 88%, transparent);
  backdrop-filter: blur(10px);
  border-bottom: 1px solid var(--border);
  box-shadow: var(--shadow-sm);
}

.header__inner {
  display: flex;
  align-items: center;
  gap: 28px;
  height: 100%;
  max-width: var(--container-max);
  padding: 0 var(--page-gutter);
  margin: 0 auto;
}

.brand {
  display: flex;
  align-items: center;
  gap: 10px;
  font-weight: 700;
  color: var(--text);
  text-decoration: none;
}

.brand__logo {
  display: grid;
  place-items: center;
  width: 36px;
  height: 36px;
  color: var(--on-primary);
  background: linear-gradient(135deg, var(--gradient-from), var(--gradient-to));
  border-radius: 10px;
}

.nav {
  display: flex;
  flex: 1;
  gap: 4px;
}

.nav__link {
  padding: 8px 14px;
  font-weight: 600;
  font-size: 0.92rem;
  color: var(--text-muted);
  text-decoration: none;
  border-radius: var(--radius-sm);
  transition: color var(--transition), background var(--transition);
}

.nav__link:hover {
  color: var(--text);
  background: var(--surface-alt);
}

/* Активная ссылка. exact-active, чтобы «Список» не горел на странице «Создать» */
.nav__link.router-link-exact-active {
  color: var(--primary);
  background: var(--primary-soft);
}

.header__right {
  display: flex;
  align-items: center;
  gap: 14px;
}

.themes {
  display: flex;
  gap: 6px;
  padding-right: 14px;
  border-right: 1px solid var(--border);
}

.theme-dot {
  width: 18px;
  height: 18px;
  padding: 0;
  cursor: pointer;
  border: 2px solid var(--surface);
  border-radius: 50%;
  box-shadow: 0 0 0 1px var(--border);
  transition: transform var(--transition), box-shadow var(--transition);
}

.theme-dot:hover {
  transform: scale(1.15);
}

.theme-dot--active {
  box-shadow: 0 0 0 2px var(--text);
}

.user {
  display: flex;
  align-items: center;
  gap: 8px;
}

.user__name {
  font-weight: 600;
}

.user__role {
  font-size: 0.75rem;
  padding: 2px 10px;
}

@media (max-width: 900px) {
  .brand__name {
    display: none;
  }
}
</style>
