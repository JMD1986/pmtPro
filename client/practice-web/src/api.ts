import type { PaymentDto, PolicyholderDto } from './types'

function getBaseUrl(): string {
  const url = import.meta.env.VITE_API_URL
  if (!url) {
    throw new Error('VITE_API_URL is not set. Add it to .env.development.')
  }
  return url.replace(/\/$/, '')
}

async function parseJson<T>(res: Response): Promise<T> {
  const text = await res.text()
  if (!res.ok) {
    throw new Error(text || res.statusText || `Request failed (${res.status})`)
  }
  return text ? (JSON.parse(text) as T) : ({} as T)
}

export async function fetchPolicyholders(): Promise<PolicyholderDto[]> {
  const res = await fetch(`${getBaseUrl()}/api/policyholders`)
  return parseJson<PolicyholderDto[]>(res)
}

export async function fetchPayments(policyholderId?: string): Promise<PaymentDto[]> {
  const params = new URLSearchParams()
  if (policyholderId) params.set('policyholderId', policyholderId)
  const qs = params.toString()
  const res = await fetch(`${getBaseUrl()}/api/payments${qs ? `?${qs}` : ''}`)
  return parseJson<PaymentDto[]>(res)
}
