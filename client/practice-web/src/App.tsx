import { useCallback, useEffect, useState } from 'react'
import { fetchPayments, fetchPolicyholders } from './api'
import type { PaymentDto, PolicyholderDto } from './types'
import './App.css'

export default function App() {
  const [policyholders, setPolicyholders] = useState<PolicyholderDto[]>([])
  const [payments, setPayments] = useState<PaymentDto[]>([])
  const [filterId, setFilterId] = useState<string>('')
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)

  const load = useCallback(async () => {
    await Promise.resolve()
    setLoading(true)
    setError(null)
    try {
      const [ph, pay] = await Promise.all([
        fetchPolicyholders(),
        fetchPayments(filterId || undefined),
      ])
      setPolicyholders(ph)
      setPayments(pay)
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Failed to load data.')
    } finally {
      setLoading(false)
    }
  }, [filterId])

  useEffect(() => {
    const id = window.setTimeout(() => {
      void load()
    }, 0)
    return () => window.clearTimeout(id)
  }, [load])

  return (
    <div className="dashboard">
      <header className="dashboard__header">
        <h1>Practice payments</h1>
        <p className="dashboard__lede">
          Sample dashboard calling the ASP.NET Core API. Run the API first, then set{' '}
          <code>VITE_API_URL</code> in <code>.env.development</code>.
        </p>
      </header>

      <section className="panel">
        <div className="panel__row">
          <label htmlFor="ph-filter">Filter by policyholder</label>
          <select
            id="ph-filter"
            value={filterId}
            onChange={(e) => setFilterId(e.target.value)}
            disabled={loading}
          >
            <option value="">All</option>
            {policyholders.map((p) => (
              <option key={p.id} value={p.id}>
                {p.name} ({p.policyNumber})
              </option>
            ))}
          </select>
          <button type="button" className="btn" onClick={() => void load()} disabled={loading}>
            Refresh
          </button>
        </div>

        {error && <p className="banner banner--error" role="alert">{error}</p>}
        {loading && <p className="muted">Loading…</p>}

        {!loading && !error && (
          <div className="table-wrap">
            <table className="table">
              <thead>
                <tr>
                  <th>When (UTC)</th>
                  <th>Policyholder</th>
                  <th>Amount</th>
                  <th>Status</th>
                  <th>Note</th>
                </tr>
              </thead>
              <tbody>
                {payments.length === 0 ? (
                  <tr>
                    <td colSpan={5} className="muted">
                      No payments match this filter.
                    </td>
                  </tr>
                ) : (
                  payments.map((row) => (
                    <tr key={row.id}>
                      <td>{new Date(row.createdAtUtc).toLocaleString()}</td>
                      <td>{row.policyholderName}</td>
                      <td className="num">{row.amount.toFixed(2)}</td>
                      <td>
                        <span className={`pill pill--${row.status.toLowerCase()}`}>{row.status}</span>
                      </td>
                      <td>{row.note ?? '—'}</td>
                    </tr>
                  ))
                )}
              </tbody>
            </table>
          </div>
        )}
      </section>

      <section className="panel">
        <h2>Policyholders</h2>
        {!loading && !error && (
          <ul className="list">
            {policyholders.map((p) => (
              <li key={p.id}>
                <strong>{p.name}</strong> — {p.email} — {p.policyNumber}
              </li>
            ))}
          </ul>
        )}
      </section>
    </div>
  )
}
