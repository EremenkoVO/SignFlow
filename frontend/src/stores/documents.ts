import { defineStore } from 'pinia'
import { ref } from 'vue'
import type { Document, CreateDocumentForm } from '@/types/document'
import apiService from '@/services/api'

export const useDocumentsStore = defineStore('documents', () => {
  const documents = ref<Document[]>([])
  const currentDocument = ref<Document | null>(null)
  const isLoading = ref(false)

  const fetchDocuments = async () => {
    try {
      isLoading.value = true
      documents.value = await apiService.getDocuments()
    } catch (error) {
      console.error('Ошибка получения документов:', error)
      throw error
    } finally {
      isLoading.value = false
    }
  }

  const fetchDocument = async (id: string) => {
    try {
      isLoading.value = true
      currentDocument.value = await apiService.getDocument(id)
      return currentDocument.value
    } catch (error) {
      console.error('Ошибка получения документа:', error)
      throw error
    } finally {
      isLoading.value = false
    }
  }

  const createDocument = async (data: CreateDocumentForm) => {
    try {
      isLoading.value = true
      const newDocument = await apiService.createDocument(data)
      documents.value.unshift(newDocument)
      return newDocument
    } catch (error) {
      console.error('Ошибка создания документа:', error)
      throw error
    } finally {
      isLoading.value = false
    }
  }

  const sendForSigning = async (id: string) => {
    try {
      isLoading.value = true
      const updatedDocument = await apiService.sendDocumentForSigning(id)
      
      // Обновляем документ в списке
      const index = documents.value.findIndex(d => d.id === id)
      if (index !== -1) {
        documents.value[index] = updatedDocument
      }
      
      // Обновляем текущий документ если это он
      if (currentDocument.value?.id === id) {
        currentDocument.value = updatedDocument
      }
      
      return updatedDocument
    } catch (error) {
      console.error('Ошибка отправки документа на подписание:', error)
      throw error
    } finally {
      isLoading.value = false
    }
  }

  const archiveDocument = async (id: string) => {
    try {
      isLoading.value = true
      await apiService.archiveDocument(id)
      
      // Удаляем документ из списка или обновляем статус
      const index = documents.value.findIndex(d => d.id === id)
      if (index !== -1) {
        documents.value.splice(index, 1)
      }
    } catch (error) {
      console.error('Ошибка архивирования документа:', error)
      throw error
    } finally {
      isLoading.value = false
    }
  }

  const searchDocuments = async (query: string) => {
    try {
      isLoading.value = true
      const results = await apiService.searchDocuments(query)
      documents.value = results
      return results
    } catch (error) {
      console.error('Ошибка поиска документов:', error)
      throw error
    } finally {
      isLoading.value = false
    }
  }

  const clearCurrentDocument = () => {
    currentDocument.value = null
  }

  return {
    documents: readonly(documents),
    currentDocument: readonly(currentDocument),
    isLoading: readonly(isLoading),
    fetchDocuments,
    fetchDocument,
    createDocument,
    sendForSigning,
    archiveDocument,
    searchDocuments,
    clearCurrentDocument
  }
})