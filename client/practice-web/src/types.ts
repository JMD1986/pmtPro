export type PaymentStatus = 'Pending' | 'Completed' | 'Failed'

export interface PolicyholderDto {
  id: string
  name: string
  email: string
  policyNumber: string
  createdAtUtc: string
}

export interface PaymentDto {
  id: string
  policyholderId: string
  policyholderName: string
  amount: number
  status: PaymentStatus
  note: string | null
  createdAtUtc: string
}
