<template>
  <q-badge :color="color" :label="label" />
</template>

<script setup>
import { computed } from 'vue'

const props = defineProps({
  status: { type: String, required: true }
})

const map = {
  Todo: { color: 'grey-6', label: 'Todo' },
  InProgress: { color: 'blue-6', label: 'In Progress' },
  Done: { color: 'positive', label: 'Done' }
}

const color = computed(() => map[props.status]?.color ?? 'grey')
const label = computed(() => map[props.status]?.label ?? props.status)
</script>
