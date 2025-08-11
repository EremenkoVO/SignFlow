<template>
  <div id="app" class="min-h-screen bg-gray-50">
    <!-- Навигационное меню -->
    <AppNavigation v-if="isAuthenticated" />
    
    <!-- Основное содержимое -->
    <main :class="isAuthenticated ? 'ml-64' : ''">
      <div class="py-6">
        <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
          <RouterView />
        </div>
      </div>
    </main>

    <!-- Уведомления -->
    <NotificationContainer />
  </div>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import { RouterView } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import AppNavigation from '@/components/layout/AppNavigation.vue'
import NotificationContainer from '@/components/common/NotificationContainer.vue'

const authStore = useAuthStore()
const isAuthenticated = computed(() => authStore.isAuthenticated)

// Проверяем аутентификацию при загрузке приложения
authStore.checkAuth()
</script>

<style scoped>
#app {
  font-family: 'Inter', -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, 'Helvetica Neue', Arial, sans-serif;
  -webkit-font-smoothing: antialiased;
  -moz-osx-font-smoothing: grayscale;
}
</style>