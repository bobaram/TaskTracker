<template>
  <div>
    <div v-if="loading" class="row justify-center q-pa-xl">
      <q-spinner size="40px" color="primary" />
    </div>

    <div v-else-if="error" class="text-negative text-center q-pa-md">
      {{ error }}
    </div>

    <div v-else-if="tasks.length === 0" class="text-grey-6 text-center q-pa-xl">
      No tasks yet.
    </div>

    <div v-else class="q-gutter-md">
      <TaskCard
        v-for="task in tasks"
        :key="task.id"
        :task="task"
        @edit="$emit('edit', task)"
        @delete="$emit('delete', task)"
        @status-change="(task, status) => $emit('status-change', task, status)"
      />
    </div>
  </div>
</template>

<script setup>
import TaskCard from './TaskCard.vue'

defineProps({
  tasks: { type: Array, default: () => [] },
  loading: Boolean,
  error: String
})

defineEmits(['edit', 'delete', 'status-change'])
</script>
