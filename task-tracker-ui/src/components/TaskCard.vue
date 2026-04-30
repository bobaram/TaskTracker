<template>
  <q-card flat bordered>
    <q-card-section>
      <div class="row items-start justify-between no-wrap">
        <div class="col">
          <div class="text-subtitle1 text-weight-medium">{{ task.title }}</div>
          <div v-if="task.description" class="text-body2 text-grey-7 q-mt-xs">{{ task.description }}</div>
          <div v-if="task.dueDate" class="text-caption text-grey-6 q-mt-xs">
            Due {{ formatDate(task.dueDate) }}
          </div>
        </div>

        <div class="q-ml-sm cursor-pointer">
          <StatusBadge :status="task.status" />
          <q-menu>
            <q-list dense>
              <q-item
                v-for="option in statusOptions"
                :key="option.value"
                clickable
                v-close-popup
                @click="$emit('status-change', task, option.value)"
              >
                <q-item-section>{{ option.label }}</q-item-section>
              </q-item>
            </q-list>
          </q-menu>
        </div>
      </div>
    </q-card-section>

    <q-separator />

    <q-card-actions align="right">
      <q-btn icon="edit" flat dense round @click="$emit('edit', task)" />
      <q-btn icon="delete" flat dense round color="negative" @click="$emit('delete', task)" />
    </q-card-actions>
  </q-card>
</template>

<script setup>
import StatusBadge from './StatusBadge.vue'

defineProps({
  task: { type: Object, required: true }
})

defineEmits(['edit', 'delete', 'status-change'])

const statusOptions = [
  { label: 'Todo', value: 'Todo' },
  { label: 'In Progress', value: 'InProgress' },
  { label: 'Done', value: 'Done' }
]

function formatDate (iso) {
  return new Date(iso).toLocaleDateString(undefined, { day: 'numeric', month: 'short', year: 'numeric' })
}
</script>
