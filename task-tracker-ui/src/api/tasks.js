import axios from 'axios'

const http = axios.create({
  baseURL: '/api'
})

export const taskApi = {
  getAll: () => http.get('/tasks'),
  getById: (id) => http.get(`/tasks/${id}`),
  create: (data) => http.post('/tasks', data),
  update: (id, data) => http.put(`/tasks/${id}`, data),
  remove: (id) => http.delete(`/tasks/${id}`)
}
