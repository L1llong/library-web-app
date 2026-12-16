import { createRouter, createWebHistory } from 'vue-router'
import RequestList from './pages/RequestList.vue'
import RequestNew from './pages/RequestNew.vue'
import Login from './pages/Login.vue'
import NotFound from './pages/NotFound.vue'

export const router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: '/', component: RequestList },
    { path: '/new', component: RequestNew },
    { path: '/login', component: Login },
    // Любой неизвестный адрес -> страница 404 (должен быть последним)
    { path: '/:pathMatch(.*)*', component: NotFound }
  ]
})
