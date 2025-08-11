import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import type { User, LoginRequest, RegisterRequest } from '@/types/auth'
import apiService from '@/services/api'

export const useAuthStore = defineStore('auth', () => {
  const user = ref<User | null>(null)
  const token = ref<string | null>(null)
  const isLoading = ref(false)

  const isAuthenticated = computed(() => !!user.value && !!token.value)
  const isAdmin = computed(() => user.value?.roles.includes('Administrator') ?? false)

  const login = async (credentials: LoginRequest) => {
    try {
      isLoading.value = true
      const response = await apiService.login(credentials)
      
      user.value = response.user
      token.value = response.token
      
      // Сохраняем в localStorage
      localStorage.setItem('authToken', response.token)
      localStorage.setItem('user', JSON.stringify(response.user))
      
      return response
    } catch (error) {
      console.error('Ошибка входа:', error)
      throw error
    } finally {
      isLoading.value = false
    }
  }

  const register = async (userData: RegisterRequest) => {
    try {
      isLoading.value = true
      const response = await apiService.register(userData)
      
      user.value = response.user
      token.value = response.token
      
      // Сохраняем в localStorage
      localStorage.setItem('authToken', response.token)
      localStorage.setItem('user', JSON.stringify(response.user))
      
      return response
    } catch (error) {
      console.error('Ошибка регистрации:', error)
      throw error
    } finally {
      isLoading.value = false
    }
  }

  const logout = async () => {
    try {
      await apiService.logout()
    } catch (error) {
      console.error('Ошибка выхода:', error)
    } finally {
      // Очищаем состояние независимо от результата
      user.value = null
      token.value = null
      localStorage.removeItem('authToken')
      localStorage.removeItem('user')
    }
  }

  const checkAuth = async () => {
    const storedToken = localStorage.getItem('authToken')
    const storedUser = localStorage.getItem('user')
    
    if (storedToken && storedUser) {
      try {
        token.value = storedToken
        // Проверяем актуальность токена, получив текущего пользователя
        const currentUser = await apiService.getCurrentUser()
        user.value = currentUser
        
        // Обновляем сохраненного пользователя
        localStorage.setItem('user', JSON.stringify(currentUser))
      } catch (error) {
        console.error('Токен недействителен:', error)
        // Очищаем неверные данные
        logout()
      }
    }
  }

  const updateUser = (updatedUser: User) => {
    user.value = updatedUser
    localStorage.setItem('user', JSON.stringify(updatedUser))
  }

  return {
    user: readonly(user),
    token: readonly(token),
    isLoading: readonly(isLoading),
    isAuthenticated,
    isAdmin,
    login,
    register,
    logout,
    checkAuth,
    updateUser
  }
})