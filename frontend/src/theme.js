// Переключение цветовых палитр (CSS-переменные в styles.css, атрибут data-theme на <html>).
import { ref } from 'vue'

const STORAGE_KEY = 'theme'

export const DEFAULT_THEME = 'reading-room'

// color — образец для кружка-переключателя в шапке
export const THEMES = [
  { id: 'reading-room', label: 'Читальный зал', color: '#2f6f5e' },
  { id: 'old-binding', label: 'Старый переплёт', color: '#8a3b3b' },
  { id: 'blue-notebook', label: 'Синяя тетрадь', color: '#2f5bd0' }
]

export const currentTheme = ref(DEFAULT_THEME)

function isKnown(id) {
  return THEMES.some((t) => t.id === id)
}

export function setTheme(id) {
  const theme = isKnown(id) ? id : DEFAULT_THEME
  currentTheme.value = theme
  document.documentElement.setAttribute('data-theme', theme)
  try {
    localStorage.setItem(STORAGE_KEY, theme)
  } catch {
    // localStorage может быть недоступен — тогда палитра просто не запомнится
  }
}

// Вызывается один раз в main.js до монтирования приложения
export function initTheme() {
  let saved = null
  try {
    saved = localStorage.getItem(STORAGE_KEY)
  } catch {
    // см. выше
  }
  setTheme(saved)
}
