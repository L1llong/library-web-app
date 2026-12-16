<script setup>
// Спиннер загрузки. Цвет берётся из текущего цвета текста (currentColor),
// поэтому одинаково хорошо смотрится и на кнопке, и на странице.
defineProps({
  // Диаметр, px
  size: { type: Number, default: 20 },
  // Подпись для скринридеров
  label: { type: String, default: 'Загрузка' }
})
</script>

<template>
  <span class="spinner" role="status" :aria-label="label" :style="{ width: size + 'px', height: size + 'px' }" />
</template>

<style scoped>
.spinner {
  display: inline-block;
  flex-shrink: 0;
  border: 2px solid currentColor;
  border-right-color: transparent;
  border-radius: 50%;
  opacity: 0.85;
  animation: spin 700ms linear infinite;
}
</style>
