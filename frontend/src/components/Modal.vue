<script setup>
import { onMounted, onBeforeUnmount, watch, nextTick, ref } from 'vue'

// Универсальная модалка: затемнение + карточка + крестик.
// Использование: <Modal v-model="open" title="Заголовок"> ... <template #footer> ... </template></Modal>
const props = defineProps({
  modelValue: { type: Boolean, default: false },
  title: { type: String, default: '' },
  // Максимальная ширина карточки
  width: { type: String, default: '480px' },
  // Закрывать по клику на затемнение
  closeOnOverlay: { type: Boolean, default: true }
})

const emit = defineEmits(['update:modelValue', 'close'])

const card = ref(null)
const titleId = `modal-title-${Math.random().toString(36).slice(2, 8)}`

function close() {
  emit('update:modelValue', false)
  emit('close')
}

function onOverlayClick() {
  if (props.closeOnOverlay) close()
}

// Закрытие по Esc
function onKeydown(event) {
  if (event.key === 'Escape' && props.modelValue) close()
}

onMounted(() => document.addEventListener('keydown', onKeydown))
onBeforeUnmount(() => document.removeEventListener('keydown', onKeydown))

// При открытии переносим фокус в карточку, чтобы работали клавиатура и скринридеры
watch(
  () => props.modelValue,
  async (open) => {
    if (open) {
      await nextTick()
      card.value?.focus()
    }
  }
)
</script>

<template>
  <Teleport to="body">
    <Transition name="modal">
      <div v-if="modelValue" class="overlay" @mousedown.self="onOverlayClick">
        <div ref="card" class="modal-card" role="dialog" aria-modal="true" :aria-labelledby="title ? titleId : undefined"
          tabindex="-1" :style="{ maxWidth: width }">
          <header class="modal-head">
            <h3 v-if="title" :id="titleId" class="modal-title">{{ title }}</h3>
            <button type="button" class="modal-close" aria-label="Закрыть" @click="close">
              <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"
                stroke-linecap="round" aria-hidden="true">
                <path d="M6 6l12 12M18 6L6 18" />
              </svg>
            </button>
          </header>

          <div class="modal-body">
            <slot />
          </div>

          <footer v-if="$slots.footer" class="modal-foot">
            <slot name="footer" />
          </footer>
        </div>
      </div>
    </Transition>
  </Teleport>
</template>

<style scoped>
.overlay {
  position: fixed;
  inset: 0;
  z-index: var(--z-modal);
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 20px;
  background: rgb(20 25 22 / 0.5);
  backdrop-filter: blur(3px);
}

.modal-card {
  width: 100%;
  max-height: calc(100vh - 40px);
  overflow-y: auto;
  background: var(--surface);
  border: 1px solid var(--border);
  border-radius: var(--radius-lg);
  box-shadow: var(--shadow-lg);
  outline: none;
}

.modal-head {
  display: flex;
  align-items: flex-start;
  justify-content: space-between;
  gap: 12px;
  padding: 20px 24px 0;
}

.modal-title {
  font-size: 1.15rem;
  font-weight: 700;
}

.modal-close {
  display: grid;
  place-items: center;
  width: 32px;
  height: 32px;
  margin: -4px -8px 0 auto;
  color: var(--text-muted);
  cursor: pointer;
  background: transparent;
  border: none;
  border-radius: var(--radius-sm);
  transition: background var(--transition), color var(--transition);
}

.modal-close:hover {
  color: var(--text);
  background: var(--surface-alt);
}

.modal-body {
  padding: 16px 24px 8px;
}

.modal-foot {
  display: flex;
  justify-content: flex-end;
  gap: 10px;
  padding: 16px 24px 20px;
}

/* Плавное открытие и закрытие */
.modal-enter-active,
.modal-leave-active {
  transition: opacity var(--transition-slow);
}

.modal-enter-active .modal-card,
.modal-leave-active .modal-card {
  transition: transform var(--transition-slow), opacity var(--transition-slow);
}

.modal-enter-from,
.modal-leave-to {
  opacity: 0;
}

.modal-enter-from .modal-card,
.modal-leave-to .modal-card {
  opacity: 0;
  transform: translateY(14px) scale(0.97);
}
</style>
