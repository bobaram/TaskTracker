<template>
  <q-layout view="hHh lpR fFf">
    <q-header elevated class="bg-primary">
      <q-toolbar>
        <q-toolbar-title>Task Tracker</q-toolbar-title>
        <q-btn icon="add" label="New Task" color="white" flat no-caps @click="openCreate" />
      </q-toolbar>
    </q-header>

    <q-page-container>
      <q-page padding>
        <TaskList
          :tasks="tasks"
          :loading="loading"
          :error="error"
          @edit="openEdit"
          @delete="confirmDelete"
          @status-change="changeStatus"
        />
      </q-page>
    </q-page-container>

    <q-dialog v-model="dialog.open" persistent>
      <q-card style="min-width: 420px">
        <q-card-section class="text-h6">
          {{ dialog.task ? 'Edit Task' : 'New Task' }}
        </q-card-section>
        <q-card-section>
          <TaskForm
            :initial="dialog.task"
            :is-edit="!!dialog.task"
            :loading="saving"
            @submit="onSave"
            @cancel="dialog.open = false"
          />
        </q-card-section>
      </q-card>
    </q-dialog>
  </q-layout>
</template>

<script setup>
import { ref, reactive, onMounted } from 'vue'
import { useQuasar } from 'quasar'
import { taskApi } from '../api/tasks'
import TaskList from '../components/TaskList.vue'
import TaskForm from '../components/TaskForm.vue'

const $q = useQuasar()

const tasks = ref([])
const loading = ref(false)
const saving = ref(false)
const error = ref(null)

const dialog = reactive({ open: false, task: null })

async function fetchTasks () {
  loading.value = true
  error.value = null
  try {
    const { data } = await taskApi.getAll()
    tasks.value = data
  } catch {
    error.value = 'Failed to load tasks.'
  } finally {
    loading.value = false
  }
}

function openCreate () {
  dialog.task = null
  dialog.open = true
}

function openEdit (task) {
  dialog.task = task
  dialog.open = true
}

async function onSave (payload) {
  saving.value = true
  try {
    if (dialog.task) {
      await taskApi.update(dialog.task.id, payload)
    } else {
      await taskApi.create(payload)
    }
    dialog.open = false
    await fetchTasks()
    $q.notify({ type: 'positive', message: 'Task saved.' })
  } catch {
    $q.notify({ type: 'negative', message: 'Failed to save task.' })
  } finally {
    saving.value = false
  }
}

function confirmDelete (task) {
  $q.dialog({
    title: 'Delete task',
    message: `Delete "${task.title}"?`,
    cancel: true,
    persistent: true
  }).onOk(async () => {
    try {
      await taskApi.remove(task.id)
      await fetchTasks()
      $q.notify({ type: 'positive', message: 'Task deleted.' })
    } catch {
      $q.notify({ type: 'negative', message: 'Failed to delete task.' })
    }
  })
}

async function changeStatus (task, status) {
  try {
    await taskApi.update(task.id, {
      title: task.title,
      description: task.description,
      status,
      dueDate: task.dueDate
    })
    await fetchTasks()
  } catch {
    $q.notify({ type: 'negative', message: 'Failed to update status.' })
  }
}

onMounted(fetchTasks)
</script>
