<script setup>
// Страница 404 (маршрут /:pathMatch(.*)*)
</script>

<template>
  <div class="container not-found fade-in">
    <div class="code" aria-hidden="true">404</div>
    <h1 class="page-title">Страница не найдена</h1>
    <p class="text">Возможно, адрес набран с ошибкой или страница была перемещена.</p>
    <router-link to="/" class="btn btn-primary">На главную</router-link>
  </div>
</template>

<style scoped>
.not-found {
  display: flex;
  flex-direction: column;
  align-items: center;
  padding-top: 96px;
  text-align: center;
}

.code {
  font-size: 7rem;
  font-weight: 800;
  line-height: 1;
  letter-spacing: -0.04em;
  background: linear-gradient(135deg, var(--gradient-from), var(--gradient-to));
  -webkit-background-clip: text;
  background-clip: text;
  -webkit-text-fill-color: transparent;
}

.text {
  margin: 10px 0 28px;
  color: var(--text-muted);
}
</style>
