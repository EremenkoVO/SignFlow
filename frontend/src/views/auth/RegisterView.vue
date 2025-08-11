<template>
  <div class="min-h-screen flex items-center justify-center bg-gray-50 py-12 px-4 sm:px-6 lg:px-8">
    <div class="max-w-md w-full space-y-8">
      <div>
        <h2 class="mt-6 text-center text-3xl font-extrabold text-gray-900">
          Регистрация
        </h2>
        <p class="mt-2 text-center text-sm text-gray-600">
          Уже есть аккаунт?
          <RouterLink to="/login" class="font-medium text-primary-600 hover:text-primary-500">
            Войдите в систему
          </RouterLink>
        </p>
      </div>
      
      <form class="mt-8 space-y-6" @submit.prevent="handleSubmit">
        <div class="space-y-4">
          <div class="grid grid-cols-2 gap-4">
            <div>
              <label for="firstName" class="label">Имя</label>
              <input
                id="firstName"
                v-model="form.firstName"
                type="text"
                required
                class="input"
                placeholder="Ваше имя"
              />
            </div>
            <div>
              <label for="lastName" class="label">Фамилия</label>
              <input
                id="lastName"
                v-model="form.lastName"
                type="text"
                required
                class="input"
                placeholder="Ваша фамилия"
              />
            </div>
          </div>

          <div>
            <label for="email" class="label">Email адрес</label>
            <input
              id="email"
              v-model="form.email"
              type="email"
              autocomplete="email"
              required
              class="input"
              placeholder="email@example.com"
            />
          </div>

          <div>
            <label for="phoneNumber" class="label">Номер телефона</label>
            <input
              id="phoneNumber"
              v-model="form.phoneNumber"
              type="tel"
              class="input"
              placeholder="+7 (999) 999-99-99"
            />
          </div>

          <div>
            <label for="password" class="label">Пароль</label>
            <input
              id="password"
              v-model="form.password"
              type="password"
              autocomplete="new-password"
              required
              class="input"
              placeholder="Минимум 8 символов"
            />
          </div>

          <div>
            <label for="confirmPassword" class="label">Подтвердите пароль</label>
            <input
              id="confirmPassword"
              v-model="form.confirmPassword"
              type="password"
              autocomplete="new-password"
              required
              class="input"
              placeholder="Повторите пароль"
            />
          </div>
        </div>

        <div class="flex items-center">
          <input
            id="acceptTerms"
            v-model="form.acceptTerms"
            type="checkbox"
            required
            class="h-4 w-4 text-primary-600 focus:ring-primary-500 border-gray-300 rounded"
          />
          <label for="acceptTerms" class="ml-2 block text-sm text-gray-900">
            Я принимаю 
            <a href="#" class="text-primary-600 hover:text-primary-500">условия использования</a>
            и
            <a href="#" class="text-primary-600 hover:text-primary-500">политику конфиденциальности</a>
          </label>
        </div>

        <div>
          <button
            type="submit"
            :disabled="authStore.isLoading || !isFormValid"
            class="group relative w-full flex justify-center py-2 px-4 border border-transparent text-sm font-medium rounded-md text-white bg-primary-600 hover:bg-primary-700 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-primary-500 disabled:opacity-50 disabled:cursor-not-allowed"
          >
            <span v-if="authStore.isLoading">Регистрация...</span>
            <span v-else>Зарегистрироваться</span>
          </button>
        </div>
      </form>
    </div>
  </div>
</template>

<script setup lang="ts">
import { reactive, computed } from 'vue'
import { RouterLink, useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import type { RegisterForm } from '@/types/auth'

const authStore = useAuthStore()
const router = useRouter()

const form = reactive<RegisterForm>({
  email: '',
  password: '',
  confirmPassword: '',
  firstName: '',
  lastName: '',
  phoneNumber: '',
  acceptTerms: false
})

const isFormValid = computed(() => {
  return form.email && 
         form.password && 
         form.confirmPassword && 
         form.firstName && 
         form.lastName && 
         form.password === form.confirmPassword &&
         form.acceptTerms
})

const handleSubmit = async () => {
  if (!isFormValid.value) {
    window.$notify?.error('Ошибка', 'Пожалуйста, заполните все обязательные поля')
    return
  }

  if (form.password !== form.confirmPassword) {
    window.$notify?.error('Ошибка', 'Пароли не совпадают')
    return
  }

  try {
    await authStore.register({
      email: form.email,
      password: form.password,
      firstName: form.firstName,
      lastName: form.lastName,
      phoneNumber: form.phoneNumber || undefined
    })
    
    window.$notify?.success('Добро пожаловать!', 'Ваш аккаунт успешно создан')
    router.push('/')
  } catch (error: any) {
    console.error('Ошибка регистрации:', error)
    window.$notify?.error(
      'Ошибка регистрации',
      error.response?.data?.message || 'Не удалось создать аккаунт'
    )
  }
}
</script>