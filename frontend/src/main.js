import { createApp } from 'vue'
import App from './App.vue'
import { router } from './router.js'
import { initTheme } from './theme.js'
import './styles.css'

// Применяем сохранённую палитру до монтирования, чтобы не было «вспышки» цветов
initTheme()

const app = createApp(App)
app.use(router)
app.mount('#app')
