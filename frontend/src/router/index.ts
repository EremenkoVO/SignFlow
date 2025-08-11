import { createRouter, createWebHistory } from 'vue-router'
import { useAuthStore } from '@/stores/auth'

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    {
      path: '/login',
      name: 'login',
      component: () => import('@/views/auth/LoginView.vue'),
      meta: { requiresGuest: true }
    },
    {
      path: '/register',
      name: 'register', 
      component: () => import('@/views/auth/RegisterView.vue'),
      meta: { requiresGuest: true }
    },
    {
      path: '/',
      name: 'dashboard',
      component: () => import('@/views/DashboardView.vue'),
      meta: { requiresAuth: true }
    },
    {
      path: '/documents',
      name: 'documents',
      component: () => import('@/views/documents/DocumentsView.vue'),
      meta: { requiresAuth: true }
    },
    {
      path: '/documents/create',
      name: 'create-document',
      component: () => import('@/views/documents/CreateDocumentView.vue'),
      meta: { requiresAuth: true }
    },
    {
      path: '/documents/:id',
      name: 'document-detail',
      component: () => import('@/views/documents/DocumentDetailView.vue'),
      meta: { requiresAuth: true },
      props: true
    },
    {
      path: '/signatures',
      name: 'signatures',
      component: () => import('@/views/signatures/SignaturesView.vue'),
      meta: { requiresAuth: true }
    },
    {
      path: '/sign/:token',
      name: 'external-signing',
      component: () => import('@/views/signatures/ExternalSigningView.vue'),
      props: true
    },
    {
      path: '/admin',
      name: 'admin',
      component: () => import('@/views/admin/AdminView.vue'),
      meta: { requiresAuth: true, requiresAdmin: true },
      children: [
        {
          path: 'users',
          name: 'admin-users',
          component: () => import('@/views/admin/UsersView.vue')
        },
        {
          path: 'api-keys',
          name: 'admin-api-keys',
          component: () => import('@/views/admin/ApiKeysView.vue')
        }
      ]
    },
    {
      path: '/profile',
      name: 'profile',
      component: () => import('@/views/ProfileView.vue'),
      meta: { requiresAuth: true }
    },
    {
      path: '/:pathMatch(.*)*',
      name: 'not-found',
      component: () => import('@/views/NotFoundView.vue')
    }
  ]
})

// Навигационные охранники
router.beforeEach(async (to) => {
  const authStore = useAuthStore()
  
  // Проверяем аутентификацию если еще не проверили
  if (!authStore.isAuthenticated && localStorage.getItem('authToken')) {
    await authStore.checkAuth()
  }

  // Требует аутентификации
  if (to.meta.requiresAuth && !authStore.isAuthenticated) {
    return { name: 'login', query: { redirect: to.fullPath } }
  }

  // Требует гостевого доступа (для неаутентифицированных)
  if (to.meta.requiresGuest && authStore.isAuthenticated) {
    return { name: 'dashboard' }
  }

  // Требует права администратора
  if (to.meta.requiresAdmin && !authStore.isAdmin) {
    return { name: 'dashboard' }
  }
})

export default router