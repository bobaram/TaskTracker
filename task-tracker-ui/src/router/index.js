import { route } from 'quasar/wrappers'
import { createRouter, createWebHashHistory } from 'vue-router'
import TasksPage from '../pages/TasksPage.vue'

export default route(function () {
  return createRouter({
    history: createWebHashHistory(),
    routes: [
      { path: '/', component: TasksPage }
    ]
  })
})
