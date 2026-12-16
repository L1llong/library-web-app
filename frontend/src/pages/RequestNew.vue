<script setup>
import { ref, computed } from 'vue'
import { useRouter } from 'vue-router'
import { createRequest } from '../api/requests.js'
import BookPicker from '../components/BookPicker.vue'
import Spinner from '../components/Spinner.vue'
import { getCurrentUser, ROLES } from '../auth.js'
import { getErrorMessage, extractFieldErrors, isAuthError, HTTP } from '../errors.js'
import { toast } from '../toast.js'

// Границы валидации (дублируют серверные правила)
const TITLE_MIN = 5
const TITLE_MAX = 80
const DESCRIPTION_MIN = 10
const DESCRIPTION_MAX = 500

const router = useRouter()

const form = ref({ title: '', bookId: '', description: '' })
const errors = ref({ title: '', bookId: '', description: '' })
const submitError = ref('')
const isSubmitting = ref(false)
const pickerOpen = ref(false)

// По ТЗ Manager заявки не создаёт
const canCreate = computed(() => getCurrentUser()?.role !== ROLES.MANAGER)

function clearErrors() {
  errors.value = { title: '', bookId: '', description: '' }
  submitError.value = ''
}

function validate() {
  clearErrors()

  const titleLength = form.value.title.trim().length
  if (titleLength < TITLE_MIN || titleLength > TITLE_MAX) {
    errors.value.title = `Название: от ${TITLE_MIN} до ${TITLE_MAX} символов`
  }

  // Пустое поле number даёт '' — это тоже ошибка
  const bookId = form.value.bookId
  if (!Number.isInteger(bookId) || bookId <= 0) {
    errors.value.bookId = 'ID книги: целое число больше нуля'
  }

  const descriptionLength = form.value.description.trim().length
  if (descriptionLength < DESCRIPTION_MIN || descriptionLength > DESCRIPTION_MAX) {
    errors.value.description = `Описание: от ${DESCRIPTION_MIN} до ${DESCRIPTION_MAX} символов`
  }

  return !errors.value.title && !errors.value.bookId && !errors.value.description
}

// Выбор книги в BookPicker: подставляем id, а пустое название — заполняем
function onBookPicked(book) {
  form.value.bookId = book.id
  errors.value.bookId = ''
  if (!form.value.title.trim()) {
    form.value.title = book.title
    errors.value.title = ''
  }
}

async function onCreate() {
  if (isSubmitting.value || !canCreate.value) return
  if (!validate()) return

  isSubmitting.value = true
  const result = await createRequest({
    title: form.value.title.trim(),
    bookId: form.value.bookId,
    description: form.value.description.trim()
  })
  isSubmitting.value = false

  if (!result.ok) {
    if (isAuthError(result.status)) {
      router.push({ path: '/login', query: { reason: 'auth' } })
      return
    }

    if (result.status === HTTP.BAD_REQUEST) {
      // Ошибки валидации раскладываем под поля
      const fieldErrors = extractFieldErrors(result.data)
      Object.assign(errors.value, fieldErrors)
      submitError.value = Object.keys(fieldErrors).length
        ? 'Проверьте поля формы.'
        : getErrorMessage(result.status, result.data)
      return
    }

    // 403, 404, 409, 500, 0 — общее сообщение над формой
    submitError.value = getErrorMessage(result.status, result.data)
    return
  }

  toast.success('Заявка создана')
  router.push('/')
}
</script>

<template>
  <div class="container narrow">
    <h1 class="page-title head">Создание заявки на выдачу книги</h1>

    <form class="card form fade-in" novalidate @submit.prevent="onCreate">
      <div v-if="!canCreate" class="alert alert-warning">
        Заведующий заявки не создаёт: эта роль назначает исполнителей и меняет статусы.
      </div>
      <div v-if="submitError" class="alert alert-error" role="alert">{{ submitError }}</div>

      <label class="field">
        <span class="field-label">Название книги ({{ TITLE_MIN }}–{{ TITLE_MAX }} символов)</span>
        <input v-model="form.title" class="input" :class="{ 'is-invalid': errors.title }" name="title" autofocus />
        <p v-if="errors.title" class="field-error">{{ errors.title }}</p>
      </label>

      <div class="field">
        <label class="field-label" for="bookId">ID книги</label>
        <div class="book-row">
          <input id="bookId" v-model.number="form.bookId" class="input" :class="{ 'is-invalid': errors.bookId }"
            name="bookId" type="number" min="1" step="1" />
          <button type="button" class="btn btn-secondary" @click="pickerOpen = true">Выбрать книгу</button>
        </div>
        <p v-if="errors.bookId" class="field-error">{{ errors.bookId }}</p>
        <p v-else class="field-hint">
          Номер книги из справочника. Пока справочник не подключён к серверу — выберите книгу кнопкой справа.
        </p>
      </div>

      <label class="field">
        <span class="field-label">Описание / комментарий ({{ DESCRIPTION_MIN }}–{{ DESCRIPTION_MAX }} символов)</span>
        <textarea v-model="form.description" class="input" :class="{ 'is-invalid': errors.description }"
          name="description" rows="5" />
        <p v-if="errors.description" class="field-error">{{ errors.description }}</p>
      </label>

      <div class="actions">
        <router-link to="/" class="btn btn-ghost">Отмена</router-link>
        <button type="submit" class="btn btn-primary" :disabled="isSubmitting || !canCreate">
          <Spinner v-if="isSubmitting" :size="16" />
          {{ isSubmitting ? 'Создаём…' : 'Создать заявку' }}
        </button>
      </div>
    </form>

    <BookPicker v-model="pickerOpen" :selected-id="Number.isInteger(form.bookId) ? form.bookId : null"
      @select="onBookPicked" />
  </div>
</template>

<style scoped>
.narrow {
  max-width: 720px;
}

.head {
  margin-bottom: 20px;
}

.form {
  padding: 28px;
}

.book-row {
  display: flex;
  gap: 10px;
}

.book-row .input {
  flex: 1;
}

.actions {
  display: flex;
  justify-content: flex-end;
  gap: 10px;
  margin-top: 8px;
}
</style>
