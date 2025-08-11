export interface Document {
  id: string
  title: string
  description?: string
  fileName: string
  contentType: string
  fileSize: number
  status: DocumentStatus
  createdByUser: {
    id: string
    firstName: string
    lastName: string
    email: string
  }
  createdAt: string
  expiresAt?: string
  completedAt?: string
  signatures: Signature[]
  isExpired: boolean
  isCompleted: boolean
}

export enum DocumentStatus {
  Draft = 0,
  PendingSignature = 1,
  PartiallySignned = 2,
  FullySignned = 3,
  Rejected = 4,
  Expired = 5,
  Archived = 6
}

export interface Signature {
  id: string
  documentId: string
  signerUser?: {
    id: string
    firstName: string
    lastName: string
    email: string
  }
  signerName: string
  signerEmail: string
  signerPhoneNumber?: string
  signatureType: SignatureType
  status: SignatureStatus
  signedAt?: string
  expiresAt?: string
  rejectionReason?: string
  signingOrder: number
  isExpired: boolean
  isExternal: boolean
  createdAt: string
}

export enum SignatureType {
  SimpleElectronic = 0,
  UnqualifiedElectronic = 1,
  QualifiedElectronic = 2
}

export enum SignatureStatus {
  Pending = 0,
  Signed = 1,
  Rejected = 2,
  Expired = 3
}

export interface CreateDocumentForm {
  title: string
  description: string
  file: File | null
  expiresAt?: string
}

export interface AddSignatureForm {
  signerName: string
  signerEmail: string
  signerPhoneNumber?: string
  signatureType: SignatureType
  signingOrder: number
  expiresAt?: string
}