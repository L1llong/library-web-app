<script setup>
import AppHeader from './components/AppHeader.vue'
import Toast from './components/Toast.vue'
</script>

<template>
  <AppHeader />
  <main class="app-main">
    <router-view v-slot="{ Component }">
      <Transition name="page" mode="out-in">
        <component :is="Component" />
      </Transition>
    </router-view>
  </main>
  <Toast />
</template>

<style scoped>
.app-main {
  min-height: 100vh;
  padding-top: var(--header-h);
}

.page-enter-active,
.page-leave-active {
  transition: opacity var(--transition), transform var(--transition);
}

.page-enter-from,
.page-leave-to {
  opacity: 0;
  transform: translateY(6px);
}
</style>
