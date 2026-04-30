<template>
  <q-form @submit="onSubmit">
    <q-input
      v-model="form.title"
      label="Title"
      :rules="[val => !!val || 'Title is required']"
      outlined
      dense
      class="q-mb-sm"
    />

    <q-input
      v-model="form.description"
      label="Description"
      type="textarea"
      outlined
      dense
      autogrow
      class="q-mb-sm"
    />

    <q-select
      v-if="isEdit"
      v-model="form.status"
      :options="statusOptions"
      label="Status"
      outlined
      dense
      emit-value
      map-options
      class="q-mb-sm"
    />

    <q-input
      v-model="form.dueDate"
      label="Due date"
      outlined
      dense
      class="q-mb-md"
    >
      <template #append>
        <q-icon name="event" class="cursor-pointer">
          <q-popup-proxy cover transition-show="scale" transition-hide="scale">
            <q-date v-model="form.dueDate" mask="YYYY-MM-DD">
              <div class="row items-center justify-end">
                <q-btn v-close-popup label="Close" color="primary" flat />
              </div>
            </q-date>
          </q-popup-proxy>
        </q-icon>
      </template>
    </q-input>

    <div class="row justify-end q-gutter-sm">
      <q-btn label="Cancel" flat no-caps @click="$emit('cancel')" />
      <q-btn label="Save" type="submit" color="primary" no-caps :loading="loading" />
    </div>
  </q-form>
</template>

<script setup>
import { reactive, watch } from 'vue'

const props = defineProps({
  initial: { type: Object, default: () => ({}) },
  loading: Boolean,
  isEdit: Boolean
})

const emit = defineEmits(['submit', 'cancel'])

const statusOptions = [
  { label: 'Todo', value: 'Todo' },
  { label: 'In Progress', value: 'InProgress' },
  { label: 'Done', value: 'Done' }
]

const form = reactive({
  title: '',
  description: '',
  status: 'Todo',
  dueDate: null
})

watch(() => props.initial, (val) => {
  if (val) {
    form.title = val.title ?? ''
    form.description = val.description ?? ''
    form.status = val.status ?? 'Todo'
    form.dueDate = val.dueDate ? val.dueDate.substring(0, 10) : null
  }
}, { immediate: true })

function onSubmit () {
  emit('submit', {
    title: form.title,
    description: form.description || null,
    status: form.status,
    dueDate: form.dueDate ? new Date(form.dueDate).toISOString() : null
  })
}
</script>
