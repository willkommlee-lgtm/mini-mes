// Sends a request to the server and returns the JSON answer.
export async function request<T>(url: string, init?: RequestInit): Promise<T> {
  const response = await fetch(url, init)
  if (response.ok) return response.json()

  // ASP.NET Core explains rejected input as { errors: { FieldName: ["message"] } }.
  const problem = await response.json().catch(() => null)
  const messages = problem?.errors ? Object.values(problem.errors).flat().join(' ') : problem?.title
  throw new Error(messages || `The server answered with status ${response.status}.`)
}

export function post<T>(url: string, body?: unknown): Promise<T> {
  return request<T>(url, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(body),
  })
}
