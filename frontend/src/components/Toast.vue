<script setup>
// Контейнер уведомлений. Подключается один раз в App.vue.
// Сообщения добавляются через toast.success()/error()/info() из toast.js.
import { toasts, removeToast } from '../toast.js'
</script>

<template>
  <div class="toast-host" aria-live="polite">
    <TransitionGroup name="toast">
      <div v-for="item in toasts" :key="item.id" class="toast" :class="`toast--${item.type}`" role="status">
        <span class="toast__icon" aria-hidden="true">
          <svg v-if="item.type === 'success'" width="18" height="18" viewBox="0 0 24 24" fill="none"
            stroke="currentColor" stroke-width="2.4" stroke-linecap="round" stroke-linejoin="round">
            <path d="M5 12.5l4.5 4.5L19 7.5" />
          </svg>
          <svg v-else-if="item.type === 'error'" width="18" height="18" viewBox="0 0 24 24" fill="none"
            stroke="currentColor" stroke-width="2.4" stroke-linecap="round">
            <path d="M12 7v6M12 17h.01" />
          </svg>
          <svg v-else width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.4"
            stroke-linecap="round">
            <path d="M12 11v6M12 7h.01" />
          </svg>
        </span>
        <span class="toast__text">{{ item.message }}</span>
        <button type="button" class="toast__close" aria-label="Закрыть уведомление" @click="removeToast(item.id)">
          ×
        </button>
      </div>
    </TransitionGroup>
  </div>
</template>

<style scoped>
.toast-host {
  position: fixed;
  top: calc(var(--header-h) + 16px);
  right: 20px;
  z-index: var(--z-toast);
  display: flex;
  flex-direction: column;
  gap: 10px;
  width: min(380px, calc(100vw - 40px));
  pointer-events: none;
}

.toast {
  display: flex;
  align-items: center;
  gap: 10px;
  padding: 12px 14px;
  font-size: 0.92rem;
  font-weight: 500;
  pointer-events: auto;
  background: var(--surface);
  border: 1px solid var(--border);
  border-left-width: 4px;
  border-radius: var(--radius-md);
  box-shadow: var(--shadow-lg);
}

.toast__text {
  flex: 1;
}

.toast__icon {
  display: grid;
  place-items: center;
  width: 26px;
  height: 26px;
  border-radius: 50%;
}

.toast__close {
  padding: 0 4px;
  font-size: 1.3rem;
  line-height: 1;
  color: var(--text-muted);
  cursor: pointer;
  background: none;
  border: none;
}

.toast--success {
  border-left-color: var(--success);
}

.toast--success .toast__icon {
  color: var(--success);
  background: var(--success-bg);
}

.toast--error {
  border-left-color: var(--danger);
}

.toast--error .toast__icon {
  color: var(--danger);
  background: var(--danger-bg);
}

.toast--info {
  border-left-color: var(--primary);
}

.toast--info .toast__icon {
  color: var(--primary);
  background: var(--primary-soft);
}

.toast-enter-active,
.toast-leave-active {
  transition: opacity var(--transition-slow), transform var(--transition-slow);
}

.toast-enter-from,
.toast-leave-to {
  opacity: 0;
  transform: translateX(24px);
}

.toast-move {
  transition: transform var(--transition-slow);
}
</style>
