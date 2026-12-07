const TOKEN_KEY = 'service-advice-token'

export const tokenStore = {
  get: () => localStorage.getItem(TOKEN_KEY),
  set: token => localStorage.setItem(TOKEN_KEY, token),
  clear: () => localStorage.removeItem(TOKEN_KEY)
}

export async function api(path, options = {}) {
  const headers = { 'Content-Type': 'application/json', ...options.headers }
  const token = tokenStore.get()
  if (token) headers.Authorization = `Bearer ${token}`
  const response = await fetch(`/api${path}`, { ...options, headers })
  if (!response.ok) {
    const body = await response.json().catch(() => ({}))
    const validation = body.errors && Object.values(body.errors).flat()[0]
    throw new Error(validation || body.title || 'Något gick fel. Försök igen.')
  }
  return response.status === 204 ? null : response.json()
}
