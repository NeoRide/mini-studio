import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { render, screen } from '@testing-library/react'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { AssistantList } from '../features/assistants/AssistantList'

// Un QueryClient neuf par test (cache vide), sans nouvelle tentative en cas d'erreur.
function renderWithQuery() {
  const client = new QueryClient({ defaultOptions: { queries: { retry: false } } })
  return render(
    <QueryClientProvider client={client}>
      <AssistantList />
    </QueryClientProvider>,
  )
}

// On remplace fetch : pas besoin que l'API .NET tourne pour tester le composant.
function mockFetch(status: number, body: unknown) {
  const fetchMock = vi.fn().mockResolvedValue(
    new Response(JSON.stringify(body), { status, headers: { 'Content-Type': 'application/json' } }),
  )
  vi.stubGlobal('fetch', fetchMock)
  return fetchMock
}

afterEach(() => vi.unstubAllGlobals())

describe('AssistantList', () => {
  it('affiche « Chargement… » pendant la requête', () => {
    vi.stubGlobal('fetch', vi.fn(() => new Promise(() => {}))) // une promesse qui ne se résout jamais
    renderWithQuery()
    expect(screen.getByText('Chargement…')).toBeInTheDocument()
  })

  it('appelle /api/assistants et affiche chaque assistant avec son modèle', async () => {
    const fetchMock = mockFetch(200, [
      { id: '1', name: 'Support', model: 'qwen3.5', createdAt: '2026-12-21T10:00:00Z' },
      { id: '2', name: 'Juriste', model: 'mistral-small', createdAt: '2026-12-21T09:00:00Z' },
    ])
    renderWithQuery()

    expect(await screen.findByText('Support (qwen3.5)')).toBeInTheDocument()
    expect(screen.getByText('Juriste (mistral-small)')).toBeInTheDocument()
    expect(screen.getAllByRole('listitem')).toHaveLength(2)
    expect(fetchMock).toHaveBeenCalledWith('/api/assistants')
  })

  it('affiche un message quand il n’y a aucun assistant', async () => {
    mockFetch(200, [])
    renderWithQuery()
    expect(await screen.findByText('Aucun assistant pour l’instant.')).toBeInTheDocument()
  })

  it('affiche une alerte si l’API répond une erreur', async () => {
    mockFetch(500, { error: 'boom' })
    renderWithQuery()
    expect(await screen.findByRole('alert')).toHaveTextContent('Impossible de charger les assistants.')
  })
})
