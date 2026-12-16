<script setup>
import { computed } from 'vue'
import { STATUS, getStatusLabel } from '../statuses.js'

// Цветной бейдж статуса: New — голубой, InProgress — жёлтый, Closed — зелёный, Cancelled — серый
const props = defineProps({
  status: { type: String, required: true }
})

const modifier = computed(
  () =>
    ({
      [STATUS.NEW]: 'new',
      [STATUS.IN_PROGRESS]: 'progress',
      [STATUS.CLOSED]: 'closed',
      [STATUS.CANCELLED]: 'cancelled'
    })[props.status] || 'cancelled'
)
</script>

<template>
  <span class="badge" :class="`badge--${modifier}`">
    <span class="badge__dot" />
    {{ getStatusLabel(status) }}
  </span>
</template>

<style scoped>
.badge {
  display: inline-flex;
  align-items: center;
  gap: 6px;
  padding: 3px 10px;
  font-size: 0.8rem;
  font-weight: 600;
  white-space: nowrap;
  border-radius: var(--radius-pill);
}

.badge__dot {
  width: 6px;
  height: 6px;
  background: currentColor;
  border-radius: 50%;
}

.badge--new {
  color: var(--status-new-fg);
  background: var(--status-new-bg);
}

.badge--progress {
  color: var(--status-progress-fg);
  background: var(--status-progress-bg);
}

.badge--closed {
  color: var(--status-closed-fg);
  background: var(--status-closed-bg);
}

.badge--cancelled {
  color: var(--status-cancelled-fg);
  background: var(--status-cancelled-bg);
}
</style>
