<template>
  <span :class="badgeClasses">
    {{ statusText }}
  </span>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import { DocumentStatus } from '@/types/document'

const props = defineProps<{
  status: DocumentStatus
}>()

const statusConfig = {
  [DocumentStatus.Draft]: {
    text: 'Черновик',
    classes: 'bg-gray-100 text-gray-800'
  },
  [DocumentStatus.PendingSignature]: {
    text: 'На подписании',
    classes: 'bg-yellow-100 text-yellow-800'
  },
  [DocumentStatus.PartiallySignned]: {
    text: 'Частично подписан',
    classes: 'bg-blue-100 text-blue-800'
  },
  [DocumentStatus.FullySignned]: {
    text: 'Подписан',
    classes: 'bg-green-100 text-green-800'
  },
  [DocumentStatus.Rejected]: {
    text: 'Отклонен',
    classes: 'bg-red-100 text-red-800'
  },
  [DocumentStatus.Expired]: {
    text: 'Просрочен',
    classes: 'bg-red-100 text-red-800'
  },
  [DocumentStatus.Archived]: {
    text: 'Архивирован',
    classes: 'bg-gray-100 text-gray-800'
  }
}

const statusText = computed(() => statusConfig[props.status]?.text || 'Неизвестно')

const badgeClasses = computed(() => 
  `inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium ${statusConfig[props.status]?.classes || 'bg-gray-100 text-gray-800'}`
)
</script>