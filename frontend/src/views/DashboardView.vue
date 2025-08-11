<template>
  <div>
    <!-- Заголовок страницы -->
    <div class="page-header">
      <div class="sm:flex sm:items-center sm:justify-between">
        <div>
          <h1 class="page-title">Главная панель</h1>
          <p class="mt-2 text-sm text-gray-700">
            Добро пожаловать, {{ authStore.user?.firstName }}! Обзор вашей активности.
          </p>
        </div>
        <div class="mt-4 sm:mt-0">
          <RouterLink to="/documents/create" class="btn-primary">
            <DocumentPlusIcon class="-ml-1 mr-2 h-5 w-5" />
            Создать документ
          </RouterLink>
        </div>
      </div>
    </div>

    <!-- Статистические карточки -->
    <div class="grid grid-cols-1 gap-6 sm:grid-cols-2 lg:grid-cols-4 mb-8">
      <div class="card">
        <div class="flex items-center">
          <div class="flex-shrink-0">
            <DocumentTextIcon class="h-8 w-8 text-primary-600" />
          </div>
          <div class="ml-4">
            <p class="text-sm font-medium text-gray-500">Всего документов</p>
            <p class="text-2xl font-semibold text-gray-900">{{ stats.totalDocuments }}</p>
          </div>
        </div>
      </div>

      <div class="card">
        <div class="flex items-center">
          <div class="flex-shrink-0">
            <ClockIcon class="h-8 w-8 text-yellow-600" />
          </div>
          <div class="ml-4">
            <p class="text-sm font-medium text-gray-500">Ожидают подписания</p>
            <p class="text-2xl font-semibold text-gray-900">{{ stats.pendingSignatures }}</p>
          </div>
        </div>
      </div>

      <div class="card">
        <div class="flex items-center">
          <div class="flex-shrink-0">
            <CheckCircleIcon class="h-8 w-8 text-green-600" />
          </div>
          <div class="ml-4">
            <p class="text-sm font-medium text-gray-500">Завершенные</p>
            <p class="text-2xl font-semibold text-gray-900">{{ stats.completedDocuments }}</p>
          </div>
        </div>
      </div>

      <div class="card">
        <div class="flex items-center">
          <div class="flex-shrink-0">
            <PencilSquareIcon class="h-8 w-8 text-blue-600" />
          </div>
          <div class="ml-4">
            <p class="text-sm font-medium text-gray-500">Мои подписи</p>
            <p class="text-2xl font-semibold text-gray-900">{{ stats.mySignatures }}</p>
          </div>
        </div>
      </div>
    </div>

    <div class="grid grid-cols-1 lg:grid-cols-2 gap-8">
      <!-- Последние документы -->
      <div class="card">
        <div class="flex items-center justify-between mb-4">
          <h3 class="text-lg font-medium text-gray-900">Последние документы</h3>
          <RouterLink to="/documents" class="text-sm text-primary-600 hover:text-primary-500">
            Показать все
          </RouterLink>
        </div>
        
        <div class="space-y-3">
          <div v-if="recentDocuments.length === 0" class="text-center py-8 text-gray-500">
            <DocumentTextIcon class="mx-auto h-12 w-12 text-gray-300" />
            <p class="mt-2">У вас пока нет документов</p>
            <RouterLink to="/documents/create" class="mt-2 text-primary-600 hover:text-primary-500">
              Создать первый документ
            </RouterLink>
          </div>
          
          <div
            v-for="doc in recentDocuments"
            :key="doc.id"
            class="flex items-center justify-between p-3 hover:bg-gray-50 rounded-lg cursor-pointer"
            @click="router.push(`/documents/${doc.id}`)"
          >
            <div class="flex items-center space-x-3">
              <div class="flex-shrink-0">
                <DocumentTextIcon class="h-5 w-5 text-gray-400" />
              </div>
              <div>
                <p class="text-sm font-medium text-gray-900 truncate">{{ doc.title }}</p>
                <p class="text-xs text-gray-500">{{ formatDate(doc.createdAt) }}</p>
              </div>
            </div>
            <div>
              <StatusBadge :status="doc.status" />
            </div>
          </div>
        </div>
      </div>

      <!-- Ожидающие подписания -->
      <div class="card">
        <div class="flex items-center justify-between mb-4">
          <h3 class="text-lg font-medium text-gray-900">Ожидают вашей подписи</h3>
          <RouterLink to="/signatures" class="text-sm text-primary-600 hover:text-primary-500">
            Показать все
          </RouterLink>
        </div>
        
        <div class="space-y-3">
          <div v-if="pendingSignatureDocuments.length === 0" class="text-center py-8 text-gray-500">
            <PencilSquareIcon class="mx-auto h-12 w-12 text-gray-300" />
            <p class="mt-2">Нет документов для подписи</p>
          </div>
          
          <div
            v-for="doc in pendingSignatureDocuments"
            :key="doc.id"
            class="flex items-center justify-between p-3 hover:bg-gray-50 rounded-lg cursor-pointer"
            @click="router.push(`/documents/${doc.id}`)"
          >
            <div class="flex items-center space-x-3">
              <div class="flex-shrink-0">
                <PencilSquareIcon class="h-5 w-5 text-yellow-500" />
              </div>
              <div>
                <p class="text-sm font-medium text-gray-900 truncate">{{ doc.title }}</p>
                <p class="text-xs text-gray-500">от {{ doc.createdByUser.firstName }} {{ doc.createdByUser.lastName }}</p>
              </div>
            </div>
            <div class="flex items-center space-x-2">
              <span v-if="doc.expiresAt" class="text-xs text-red-600">
                до {{ formatDate(doc.expiresAt) }}
              </span>
              <ChevronRightIcon class="h-4 w-4 text-gray-400" />
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, computed } from 'vue'
import { RouterLink, useRouter } from 'vue-router'
import {
  DocumentTextIcon,
  DocumentPlusIcon,
  ClockIcon,
  CheckCircleIcon,
  PencilSquareIcon,
  ChevronRightIcon
} from '@heroicons/vue/24/outline'
import { useAuthStore } from '@/stores/auth'
import { useDocumentsStore } from '@/stores/documents'
import StatusBadge from '@/components/documents/StatusBadge.vue'
import type { Document } from '@/types/document'

const authStore = useAuthStore()
const documentsStore = useDocumentsStore()
const router = useRouter()

const recentDocuments = ref<Document[]>([])
const pendingSignatureDocuments = ref<Document[]>([])

const stats = computed(() => ({
  totalDocuments: documentsStore.documents.length,
  pendingSignatures: documentsStore.documents.filter(d => d.status === 1).length,
  completedDocuments: documentsStore.documents.filter(d => d.status === 3).length,
  mySignatures: documentsStore.documents.reduce((sum, d) => sum + d.signatures.length, 0)
}))

const formatDate = (dateString: string) => {
  return new Date(dateString).toLocaleDateString('ru-RU')
}

onMounted(async () => {
  try {
    await documentsStore.fetchDocuments()
    
    // Получаем последние 5 документов
    recentDocuments.value = documentsStore.documents
      .slice()
      .sort((a, b) => new Date(b.createdAt).getTime() - new Date(a.createdAt).getTime())
      .slice(0, 5)
    
    // TODO: Получить документы, ожидающие подписи текущим пользователем
    // Пока что эмулируем
    pendingSignatureDocuments.value = []
  } catch (error) {
    console.error('Ошибка загрузки данных дашборда:', error)
    window.$notify?.error('Ошибка', 'Не удалось загрузить данные')
  }
})
</script>