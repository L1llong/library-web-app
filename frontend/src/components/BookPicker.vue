<script setup>
import { ref, watch } from 'vue'
import Modal from './Modal.vue'
import Spinner from './Spinner.vue'
import { getBooks } from '../api/catalog.js'

// Модалка выбора книги из справочника.
// Источник данных — api/catalog.js (сейчас заглушка, потом GET /api/books).
const props = defineProps({
  modelValue: { type: Boolean, default: false },
  // Подсветить уже выбранную книгу
  selectedId: { type: Number, default: null }
})

const emit = defineEmits(['update:modelValue', 'select'])

const books = ref([])
const loading = ref(false)

// Справочник загружаем при каждом открытии, чтобы видеть свежие данные
watch(
  () => props.modelValue,
  async (open) => {
    if (!open) return
    loading.value = true
    books.value = await getBooks()
    loading.value = false
  }
)

function pick(book) {
  emit('select', book)
  emit('update:modelValue', false)
}
</script>

<template>
  <Modal :model-value="modelValue" title="Выбор книги" width="520px" @update:model-value="emit('update:modelValue', $event)">
    <div v-if="loading" class="picker-state">
      <Spinner :size="24" />
    </div>

    <ul v-else class="book-list">
      <li v-for="book in books" :key="book.id">
        <button type="button" class="book" :class="{ 'book--active': book.id === selectedId }" @click="pick(book)">
          <span class="book__id">{{ book.id }}</span>
          <span class="book__info">
            <span class="book__title">{{ book.title }}</span>
            <span v-if="book.author" class="book__author">{{ book.author }}</span>
          </span>
        </button>
      </li>
    </ul>
  </Modal>
</template>

<style scoped>
.picker-state {
  display: flex;
  justify-content: center;
  padding: 32px 0;
  color: var(--primary);
}

.book-list {
  display: flex;
  flex-direction: column;
  gap: 8px;
  padding: 0 0 12px;
  margin: 0;
  list-style: none;
}

.book {
  display: flex;
  align-items: center;
  gap: 14px;
  width: 100%;
  padding: 12px 14px;
  text-align: left;
  cursor: pointer;
  background: var(--surface);
  border: 1px solid var(--border);
  border-radius: var(--radius-md);
  transition: background var(--transition), border-color var(--transition), transform var(--transition);
}

.book:hover {
  background: var(--primary-soft);
  border-color: var(--primary);
  transform: translateX(2px);
}

.book--active {
  border-color: var(--primary);
  background: var(--primary-soft);
}

.book__id {
  display: grid;
  flex-shrink: 0;
  place-items: center;
  width: 34px;
  height: 34px;
  font-weight: 700;
  color: var(--primary);
  background: var(--primary-soft);
  border-radius: var(--radius-sm);
}

.book__info {
  display: flex;
  flex-direction: column;
}

.book__title {
  font-weight: 600;
}

.book__author {
  font-size: 0.85rem;
  color: var(--text-muted);
}
</style>
