<template>
  <nav class="bg-white shadow-sm border-r border-gray-200 fixed left-0 top-0 bottom-0 w-64 z-30">
    <!-- Логотип -->
    <div class="flex items-center justify-between h-16 px-4 border-b border-gray-200">
      <div class="flex items-center">
        <div class="flex-shrink-0">
          <h1 class="text-xl font-bold text-primary-600">SignatureFlow</h1>
        </div>
      </div>
    </div>

    <!-- Навигационное меню -->
    <div class="mt-6">
      <nav class="px-2">
        <div class="space-y-1">
          <!-- Главная -->
          <RouterLink
            to="/"
            class="nav-item"
            :class="{ 'nav-item-active': $route.name === 'dashboard' }"
          >
            <HomeIcon class="nav-icon" />
            Главная
          </RouterLink>

          <!-- Документы -->
          <RouterLink
            to="/documents"
            class="nav-item"
            :class="{ 'nav-item-active': $route.path.startsWith('/documents') }"
          >
            <DocumentTextIcon class="nav-icon" />
            Документы
          </RouterLink>

          <!-- Подписи -->
          <RouterLink
            to="/signatures"
            class="nav-item"
            :class="{ 'nav-item-active': $route.name === 'signatures' }"
          >
            <PencilSquareIcon class="nav-icon" />
            Подписи
          </RouterLink>

          <!-- Администрирование (только для админов) -->
          <template v-if="authStore.isAdmin">
            <div class="pt-4">
              <div class="px-3 py-2">
                <p class="text-xs font-semibold text-gray-400 uppercase tracking-wider">
                  Администрирование
                </p>
              </div>
              
              <RouterLink
                to="/admin/users"
                class="nav-item"
                :class="{ 'nav-item-active': $route.name === 'admin-users' }"
              >
                <UsersIcon class="nav-icon" />
                Пользователи
              </RouterLink>

              <RouterLink
                to="/admin/api-keys"
                class="nav-item"
                :class="{ 'nav-item-active': $route.name === 'admin-api-keys' }"
              >
                <KeyIcon class="nav-icon" />
                API Ключи
              </RouterLink>
            </div>
          </template>
        </div>
      </nav>
    </div>

    <!-- Пользовательское меню -->
    <div class="absolute bottom-0 left-0 right-0 border-t border-gray-200">
      <Menu as="div" class="relative">
        <div>
          <MenuButton class="w-full flex items-center px-4 py-3 text-sm text-left hover:bg-gray-50 focus:outline-none focus:bg-gray-50 transition-colors">
            <div class="flex-shrink-0">
              <div class="h-8 w-8 rounded-full bg-primary-600 flex items-center justify-center">
                <span class="text-sm font-medium text-white">
                  {{ userInitials }}
                </span>
              </div>
            </div>
            <div class="ml-3 flex-1">
              <p class="text-sm font-medium text-gray-700">{{ userFullName }}</p>
              <p class="text-xs text-gray-500">{{ authStore.user?.email }}</p>
            </div>
            <ChevronUpIcon class="ml-2 h-5 w-5 text-gray-400" />
          </MenuButton>
        </div>

        <transition
          enter-active-class="transition ease-out duration-100"
          enter-from-class="transform opacity-0 scale-95"
          enter-to-class="transform opacity-100 scale-100"
          leave-active-class="transition ease-in duration-75"
          leave-from-class="transform opacity-100 scale-100"
          leave-to-class="transform opacity-0 scale-95"
        >
          <MenuItems class="absolute bottom-full left-0 right-0 mb-1 bg-white rounded-md shadow-lg ring-1 ring-black ring-opacity-5 focus:outline-none">
            <div class="py-1">
              <MenuItem v-slot="{ active }">
                <RouterLink
                  to="/profile"
                  :class="[
                    active ? 'bg-gray-100' : '',
                    'block px-4 py-2 text-sm text-gray-700'
                  ]"
                >
                  <UserIcon class="inline-block w-4 h-4 mr-2" />
                  Профиль
                </RouterLink>
              </MenuItem>
              
              <MenuItem v-slot="{ active }">
                <button
                  @click="handleLogout"
                  :class="[
                    active ? 'bg-gray-100' : '',
                    'w-full text-left block px-4 py-2 text-sm text-gray-700'
                  ]"
                >
                  <ArrowRightOnRectangleIcon class="inline-block w-4 h-4 mr-2" />
                  Выйти
                </button>
              </MenuItem>
            </div>
          </MenuItems>
        </transition>
      </Menu>
    </div>
  </nav>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import { RouterLink, useRouter } from 'vue-router'
import { Menu, MenuButton, MenuItems, MenuItem } from '@headlessui/vue'
import {
  HomeIcon,
  DocumentTextIcon,
  PencilSquareIcon,
  UsersIcon,
  KeyIcon,
  UserIcon,
  ChevronUpIcon,
  ArrowRightOnRectangleIcon
} from '@heroicons/vue/24/outline'
import { useAuthStore } from '@/stores/auth'

const authStore = useAuthStore()
const router = useRouter()

const userFullName = computed(() => {
  const user = authStore.user
  return user ? `${user.firstName} ${user.lastName}` : ''
})

const userInitials = computed(() => {
  const user = authStore.user
  return user ? `${user.firstName[0]}${user.lastName[0]}`.toUpperCase() : ''
})

const handleLogout = async () => {
  try {
    await authStore.logout()
    router.push('/login')
  } catch (error) {
    console.error('Ошибка выхода:', error)
  }
}
</script>

<style scoped>
.nav-item {
  @apply group flex items-center px-3 py-2 text-sm font-medium text-gray-700 rounded-md hover:text-gray-900 hover:bg-gray-50 transition-colors;
}

.nav-item-active {
  @apply bg-primary-50 border-r-2 border-primary-500 text-primary-700;
}

.nav-icon {
  @apply mr-3 flex-shrink-0 h-5 w-5 text-gray-400 group-hover:text-gray-500;
}

.nav-item-active .nav-icon {
  @apply text-primary-500;
}
</style>