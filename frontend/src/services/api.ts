import axios, { type AxiosInstance, type AxiosResponse } from 'axios'
import type { AuthResponse, LoginRequest, RegisterRequest, User } from '@/types/auth'
import type { Document, CreateDocumentForm } from '@/types/document'

class ApiService {
  private api: AxiosInstance

  constructor() {
    this.api = axios.create({
      baseURL: '/api',
      timeout: 10000,
      headers: {
        'Content-Type': 'application/json',
      },
    })

    this.setupInterceptors()
  }

  private setupInterceptors() {
    // Добавляем токен к каждому запросу
    this.api.interceptors.request.use((config) => {
      const token = localStorage.getItem('authToken')
      if (token) {
        config.headers.Authorization = `Bearer ${token}`
      }
      return config
    })

    // Обрабатываем ответы и ошибки
    this.api.interceptors.response.use(
      (response: AxiosResponse) => response,
      async (error) => {
        if (error.response?.status === 401) {
          // Токен недействителен, очищаем хранилище и перенаправляем на login
          localStorage.removeItem('authToken')
          localStorage.removeItem('user')
          window.location.href = '/login'
        }
        return Promise.reject(error)
      }
    )
  }

  // Аутентификация
  async login(credentials: LoginRequest): Promise<AuthResponse> {
    const response = await this.api.post<AuthResponse>('/auth/login', credentials)
    return response.data
  }

  async register(userData: RegisterRequest): Promise<AuthResponse> {
    const response = await this.api.post<AuthResponse>('/auth/register', userData)
    return response.data
  }

  async logout(): Promise<void> {
    await this.api.post('/auth/logout')
  }

  async getCurrentUser(): Promise<User> {
    const response = await this.api.get<User>('/auth/me')
    return response.data
  }

  // Документы
  async getDocuments(): Promise<Document[]> {
    const response = await this.api.get<Document[]>('/documents')
    return response.data
  }

  async getDocument(id: string): Promise<Document> {
    const response = await this.api.get<Document>(`/documents/${id}`)
    return response.data
  }

  async createDocument(data: CreateDocumentForm): Promise<Document> {
    const formData = new FormData()
    formData.append('title', data.title)
    formData.append('description', data.description)
    if (data.file) {
      formData.append('file', data.file)
    }
    if (data.expiresAt) {
      formData.append('expiresAt', data.expiresAt)
    }

    const response = await this.api.post<Document>('/documents', formData, {
      headers: {
        'Content-Type': 'multipart/form-data',
      },
    })
    return response.data
  }

  async sendDocumentForSigning(id: string): Promise<Document> {
    const response = await this.api.post<Document>(`/documents/${id}/send-for-signing`)
    return response.data
  }

  async archiveDocument(id: string): Promise<void> {
    await this.api.post(`/documents/${id}/archive`)
  }

  async searchDocuments(query: string): Promise<Document[]> {
    const response = await this.api.get<Document[]>('/documents/search', {
      params: { query }
    })
    return response.data
  }

  // Подписи
  async getDocumentSignatures(documentId: string) {
    const response = await this.api.get(`/documents/${documentId}/signatures`)
    return response.data
  }

  async signDocument(signatureId: string, signatureData: string, metadata?: string) {
    const response = await this.api.post(`/signatures/${signatureId}/sign`, {
      signatureData,
      metadata
    })
    return response.data
  }

  async rejectSignature(signatureId: string, reason: string) {
    const response = await this.api.post(`/signatures/${signatureId}/reject`, {
      reason
    })
    return response.data
  }

  // Администрирование
  async getUsers(): Promise<User[]> {
    const response = await this.api.get<User[]>('/admin/users')
    return response.data
  }

  async updateUser(id: string, userData: Partial<User>): Promise<User> {
    const response = await this.api.put<User>(`/admin/users/${id}`, userData)
    return response.data
  }

  async deactivateUser(id: string): Promise<void> {
    await this.api.post(`/admin/users/${id}/deactivate`)
  }

  async activateUser(id: string): Promise<void> {
    await this.api.post(`/admin/users/${id}/activate`)
  }
}

export default new ApiService()