import { useEffect, useState } from 'react'
import { api, tokenStore } from './api.js'

const accounts = [
  ['Analytiker', 'analytiker@demo.se'],
  ['Återförsäljarchef', 'chef@demo.se'],
  ['Tekniker', 'tekniker@demo.se']
]

export default function App() {
  const [user, setUser] = useState(null)
  const [checking, setChecking] = useState(Boolean(tokenStore.get()))

  useEffect(() => {
    if (!tokenStore.get()) return
    api('/auth/me').then(setUser).catch(tokenStore.clear).finally(() => setChecking(false))
  }, [])

  if (checking) return <Loading text="Kontrollerar inloggningen…" />
  if (!user) return <Login onLogin={setUser} />
  return <Dashboard user={user} onLogout={() => { tokenStore.clear(); setUser(null) }} />
}

function Login({ onLogin }) {
  const [email, setEmail] = useState('analytiker@demo.se')
  const [password, setPassword] = useState('Demo123!')
  const [error, setError] = useState('')
  const [loading, setLoading] = useState(false)

  async function submit(event) {
    event.preventDefault(); setError(''); setLoading(true)
    try {
      const result = await api('/auth/login', { method: 'POST', body: JSON.stringify({ email, password }) })
      tokenStore.set(result.token); onLogin(result.user)
    } catch (e) { setError(e.message) } finally { setLoading(false) }
  }

  return <main className="login-page">
    <section className="login-card">
      <p className="eyebrow">VOLVO PENTA</p>
      <h1>Service Advice Portal</h1>
      <p className="muted">Logga in för att hantera råd från motordata till verkstadsutfall.</p>
      {error && <ErrorMessage text={error} />}
      <form onSubmit={submit}>
        <label>E-post<input type="email" value={email} onChange={e => setEmail(e.target.value)} required /></label>
        <label>Lösenord<input type="password" value={password} onChange={e => setPassword(e.target.value)} required minLength="8" /></label>
        <button disabled={loading}>{loading ? 'Loggar in…' : 'Logga in'}</button>
      </form>
      <div className="demo-accounts">
        <span>Testkonton</span>
        {accounts.map(([role, account]) => <button className="link-button" key={account} onClick={() => { setEmail(account); setPassword('Demo123!') }}>{role}</button>)}
      </div>
    </section>
  </main>
}

function Dashboard({ user, onLogout }) {
  const [advices, setAdvices] = useState([])
  const [engines, setEngines] = useState([])
  const [technicians, setTechnicians] = useState([])
  const [stats, setStats] = useState(null)
  const [statusFilter, setStatusFilter] = useState('Alla')
  const [priorityFilter, setPriorityFilter] = useState('Alla')
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')

  async function load() {
    setError(''); setLoading(true)
    try {
      const calls = [api('/service-advices'), api('/reference/engines')]
      if (user.role === 'Återförsäljarchef') calls.push(api('/reference/technicians'))
      if (user.role === 'Analytiker') calls.push(api('/stats'))
      const [adviceData, engineData, extra] = await Promise.all(calls)
      setAdvices(adviceData); setEngines(engineData)
      if (user.role === 'Återförsäljarchef') setTechnicians(extra)
      if (user.role === 'Analytiker') setStats(extra)
    } catch (e) { setError(e.message) } finally { setLoading(false) }
  }

  useEffect(() => { load() }, [])

  return <>
    <header className="topbar">
      <div><p className="eyebrow">VOLVO PENTA</p><strong>Service Advice Portal</strong></div>
      <div className="user-box"><span>{user.name}<small>{user.role}</small></span><button className="secondary" onClick={onLogout}>Logga ut</button></div>
    </header>
    <main className="container">
      <section className="page-title"><div><h1>{roleTitle(user.role)}</h1><p className="muted">{roleHelp(user.role)}</p></div><button className="secondary" onClick={load}>Uppdatera</button></section>
      {error && <ErrorMessage text={error} />}
      {loading ? <Loading text="Hämtar serviceärenden…" /> : <>
        {user.role === 'Analytiker' && <AnalystSummary stats={stats} />}
        {user.role === 'Analytiker' && <CreateAdvice engines={engines} onSaved={load} />}
        <section><h2>Serviceärenden <span className="count">{advices.length}</span></h2>
          <div className="filters">
            <label>Status<select value={statusFilter} onChange={e => setStatusFilter(e.target.value)}><option>Alla</option><option>Skickat</option><option>Tilldelat</option><option>Rapporterat</option><option>Avslutat</option><option>Återkallat</option></select></label>
            <label>Prioritet<select value={priorityFilter} onChange={e => setPriorityFilter(e.target.value)}><option>Alla</option><option>Hög</option><option>Medel</option><option>Låg</option></select></label>
          </div>
          {advices.filter(x => (statusFilter === 'Alla' || x.status === statusFilter) && (priorityFilter === 'Alla' || x.priority === priorityFilter)).length === 0 ? <div className="empty">Det finns inga råd som matchar filtret.</div> :
            <div className="advice-grid">{advices.filter(x => (statusFilter === 'Alla' || x.status === statusFilter) && (priorityFilter === 'Alla' || x.priority === priorityFilter)).map(advice => <AdviceCard key={advice.id} advice={advice} user={user} technicians={technicians} onSaved={load} />)}</div>}
        </section>
      </>}
    </main>
  </>
}

function AnalystSummary({ stats }) {
  if (!stats) return null
  return <section className="summary-grid">
    <Summary label="Alla råd" value={stats.total} />
    <Summary label="Svar" value={stats.answered} />
    <Summary label="Svarsfrekvens" value={`${stats.responseRate} %`} />
    {stats.accuracy.map(x => <Summary key={x.adviceType} label={`Träffsäkerhet: ${x.adviceType}`} value={`${x.percent} %`} />)}
  </section>
}

function Summary({ label, value }) { return <article className="summary"><span>{label}</span><strong>{value}</strong></article> }

function CreateAdvice({ engines, onSaved }) {
  const initial = { engineId: engines[0]?.id || '', adviceType: 'Kontroll', priority: 'Medel', description: '' }
  const [form, setForm] = useState(initial)
  const [error, setError] = useState('')
  const [saving, setSaving] = useState(false)

  useEffect(() => { if (!form.engineId && engines[0]) setForm(x => ({ ...x, engineId: engines[0].id })) }, [engines])
  const field = event => setForm({ ...form, [event.target.name]: event.target.value })
  async function submit(event) {
    event.preventDefault(); setError(''); setSaving(true)
    try {
      await api('/service-advices', { method: 'POST', body: JSON.stringify({ ...form, engineId: Number(form.engineId) }) })
      setForm({ ...initial, engineId: engines[0]?.id || '' }); await onSaved()
    } catch (e) { setError(e.message) } finally { setSaving(false) }
  }
  return <details className="create-panel"><summary>+ Skapa nytt råd</summary>
    {error && <ErrorMessage text={error} />}
    <form className="form-grid" onSubmit={submit}>
      <label>Motor<select name="engineId" value={form.engineId} onChange={field} required>{engines.map(x => <option value={x.id} key={x.id}>{x.serialNumber} – {x.segment} – {x.dealerName}</option>)}</select></label>
      <label>Typ<select name="adviceType" value={form.adviceType} onChange={field}><option>Kontroll</option><option>Byte</option><option>Justering</option></select></label>
      <label>Prioritet<select name="priority" value={form.priority} onChange={field}><option>Låg</option><option>Medel</option><option>Hög</option></select></label>
      <p className="due-info">Förfallodatum sätts automatiskt: Hög 3 dagar, Medel 14 dagar, Låg 30 dagar.</p>
      <label className="wide">Beskrivning<textarea name="description" value={form.description} onChange={field} minLength="10" required /></label>
      <button disabled={saving}>{saving ? 'Sparar…' : 'Skicka råd'}</button>
    </form>
  </details>
}

function AdviceCard({ advice, user, technicians, onSaved }) {
  const [error, setError] = useState('')
  const [technicianId, setTechnicianId] = useState(advice.assignedTechnicianId || technicians[0]?.id || '')
  const [returnComment, setReturnComment] = useState('')
  const [feedback, setFeedback] = useState({ outcome: 'Fel bekräftat', actionTaken: '', workMinutes: 30 })

  async function act(path, method = 'PUT', body) {
    setError('')
    try { await api(`/service-advices/${advice.id}/${path}`, { method, body: body && JSON.stringify(body) }); await onSaved() }
    catch (e) { setError(e.message) }
  }

  return <article className={`advice-card ${advice.isOverdue ? 'overdue' : ''}`}>
    <div className="card-head"><div><span className={`priority p-${advice.priority.toLowerCase()}`}>{advice.priority}</span><h3>{advice.engineSerialNumber}</h3></div><span className="status">{advice.status}</span></div>
    <dl><div><dt>Typ</dt><dd>{advice.adviceType}</dd></div><div><dt>Motorsegment</dt><dd>{advice.engineSegment}</dd></div><div><dt>Återförsäljare</dt><dd>{advice.dealerName}</dd></div><div><dt>Skapad av</dt><dd>{advice.createdByUserName}</dd></div><div><dt>Förfallodatum</dt><dd>{advice.dueDate} {advice.isOverdue && <b>Försenat</b>}</dd></div><div><dt>Tekniker</dt><dd>{advice.assignedTechnicianName || 'Inte tilldelad'}</dd></div></dl>
    <p>{advice.description}</p>
    {advice.returnComment && <p className="note"><b>Returnerat:</b> {advice.returnComment}</p>}
    {advice.feedback && <div className="feedback"><b>{advice.feedback.outcome}</b><span>{advice.feedback.actionTaken}</span><small>{advice.feedback.workMinutes} minuter</small></div>}
    {error && <ErrorMessage text={error} />}
    {user.role === 'Analytiker' && advice.status === 'Rapporterat' && <button onClick={() => act('close')}>Avsluta råd</button>}
    {user.role === 'Analytiker' && advice.status === 'Skickat' && !advice.assignedTechnicianId && <button className="secondary" onClick={() => act('recall')}>Återkalla råd</button>}
    {user.role === 'Återförsäljarchef' && !['Rapporterat', 'Avslutat'].includes(advice.status) && <div className="actions">
      <select value={technicianId} onChange={e => setTechnicianId(e.target.value)}>{technicians.map(x => <option value={x.id} key={x.id}>{x.name}</option>)}</select>
      <button onClick={() => act('assign', 'PUT', { technicianId: Number(technicianId) })}>{advice.assignedTechnicianId ? 'Tilldela om' : 'Tilldela'}</button>
      <input placeholder="Kommentar till analytikern" value={returnComment} onChange={e => setReturnComment(e.target.value)} />
      <button className="secondary" disabled={returnComment.length < 3} onClick={() => act('return', 'PUT', { comment: returnComment })}>Skicka tillbaka</button>
    </div>}
    {user.role === 'Tekniker' && advice.assignedTechnicianId === user.id && advice.status === 'Tilldelat' && <div className="actions report">
      <select value={feedback.outcome} onChange={e => setFeedback({ ...feedback, outcome: e.target.value })}><option>Fel bekräftat</option><option>Inget fel hittat</option><option>Kunde inte utföra</option></select>
      <textarea placeholder="Vad gjorde du?" value={feedback.actionTaken} onChange={e => setFeedback({ ...feedback, actionTaken: e.target.value })} />
      <label>Tid i minuter<input type="number" min="1" max="1440" value={feedback.workMinutes} onChange={e => setFeedback({ ...feedback, workMinutes: Number(e.target.value) })} /></label>
      <button disabled={feedback.actionTaken.length < 3} onClick={() => act('feedback', 'POST', feedback)}>Rapportera utfall</button>
    </div>}
  </article>
}

function Loading({ text }) { return <div className="loading"><span className="spinner" />{text}</div> }
function ErrorMessage({ text }) { return <div className="error" role="alert">{text}</div> }
function roleTitle(role) { return role === 'Analytiker' ? 'Analysöversikt' : role === 'Återförsäljarchef' ? 'Återförsäljarens råd' : 'Mina arbetsorder' }
function roleHelp(role) { return role === 'Analytiker' ? 'Skapa råd, följ svar och avsluta rapporterade ärenden.' : role === 'Återförsäljarchef' ? 'Fördela råd till tekniker eller skicka tillbaka med kommentar.' : 'Se öppna råd och rapportera på det som är tilldelat till dig.' }
