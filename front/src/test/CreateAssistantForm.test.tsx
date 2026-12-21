import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { CreateAssistantForm } from '../features/assistants/CreateAssistantForm'

function renderForm() {
  const client = new QueryClient({ defaultOptions: { queries: { retry: false }, mutations: { retry: false } } })
  const invalidate = vi.spyOn(client, 'invalidateQueries')
  render(
    <QueryClientProvider client={client}>
      <CreateAssistantForm />
    </QueryClientProvider>,
  )
  return { invalidate }
}

function mockFetch(status: number, body: unknown) {
  const fetchMock = vi.fn().mockResolvedValue(
    new Response(JSON.stringify(body), { status, headers: { 'Content-Type': 'application/json' } }),
  )
  vi.stubGlobal('fetch', fetchMock)
  return fetchMock
}

afterEach(() => vi.unstubAllGlobals())

describe('CreateAssistantForm', () => {
  it('propose qwen3.5 comme modèle par défaut', () => {
    renderForm()
    expect(screen.getByLabelText('Modèle')).toHaveValue('qwen3.5')
  })

  it('envoie le nom et le modèle en POST puis vide le champ Nom', async () => {
    const fetchMock = mockFetch(201, { id: '42' })
    renderForm()
    const user = userEvent.setup()

    await user.type(screen.getByLabelText('Nom'), 'Support')
    await user.click(screen.getByRole('button', { name: 'Créer' }))

    await vi.waitFor(() => expect(screen.getByLabelText('Nom')).toHaveValue(''))
    const [url, init] = fetchMock.mock.calls[0]
    expect(url).toBe('/api/assistants')
    expect(init.method).toBe('POST')
    expect(init.headers).toMatchObject({ 'Content-Type': 'application/json' })
    expect(JSON.parse(init.body)).toEqual({ name: 'Support', model: 'qwen3.5' })
  })

  it('invalide la liste des assistants après une création réussie', async () => {
    mockFetch(201, { id: '42' })
    const { invalidate } = renderForm()
    const user = userEvent.setup()

    await user.type(screen.getByLabelText('Nom'), 'Support')
    await user.click(screen.getByRole('button', { name: 'Créer' }))

    await vi.waitFor(() =>
      expect(invalidate).toHaveBeenCalledWith(expect.objectContaining({ queryKey: ['assistants'] })),
    )
  })

  it('désactive le bouton pendant l’envoi', async () => {
    vi.stubGlobal('fetch', vi.fn(() => new Promise(() => {}))) // la requête ne répond jamais
    renderForm()
    const user = userEvent.setup()

    await user.type(screen.getByLabelText('Nom'), 'Support')
    await user.click(screen.getByRole('button', { name: 'Créer' }))

    expect(screen.getByRole('button', { name: 'Créer' })).toBeDisabled()
  })

  it('affiche une alerte et garde la saisie si l’API refuse', async () => {
    mockFetch(400, 'Le nom est obligatoire')
    const { invalidate } = renderForm()
    const user = userEvent.setup()

    await user.type(screen.getByLabelText('Nom'), 'Support')
    await user.click(screen.getByRole('button', { name: 'Créer' }))

    expect(await screen.findByRole('alert')).toHaveTextContent('Impossible de créer l’assistant.')
    expect(screen.getByLabelText('Nom')).toHaveValue('Support')
    expect(invalidate).not.toHaveBeenCalled()
  })
})
